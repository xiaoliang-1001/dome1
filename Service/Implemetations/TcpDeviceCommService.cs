using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace dome1.Service.Implemetations
{
    // TCP 实现：先只做连接、断开、发送
    public class TcpDeviceCommService : IDeviceCommService
    {
        // TCP 客户端
        private TcpClient? _client;

        // 网络流（发送数据用）
        private NetworkStream? _stream;

        // 内部状态
        private bool _isConnected;

        // 对外只读状态
        public bool IsConnected => _isConnected;

        // 状态变化通知
        public event EventHandler<bool>? ConnectionChanged;
       

        // 收到消息通知
        public event EventHandler<string>? MessageReceived;



        // 建立 TCP 连接
        public async Task Connect(string ip, int port)
        {
            // 已连接就不重复连接
            if (_isConnected) return;

            // 基础参数校验
            if (string.IsNullOrWhiteSpace(ip))
                throw new ArgumentException("IP 不能为空", nameof(ip));

            if (port < 1 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), "端口必须在 1~65535");

            _client = new TcpClient();
            await _client.ConnectAsync(ip, port);
            _stream = _client.GetStream();

            _isConnected = true;
            ConnectionChanged?.Invoke(this, true);
            // 后台开始接收消息
            _ = Task.Run(ReceiveLoopAsync);

        }

        // 断开连接并释放资源
        public Task Disconnect()
        {
            // 未连接直接返回
            if (!_isConnected) return Task.CompletedTask;

            try
            {
                _stream?.Close();
                _client?.Close();
            }
            finally
            {
                _stream = null;
                _client = null;
                _isConnected = false;

                // 通知外层：已断开
                ConnectionChanged?.Invoke(this, false);
            }

            return Task.CompletedTask;
        }

        // 发送文本
        public async Task Send(string message)
        {
            // 必须先连接
            if (!_isConnected || _stream is null)
                throw new InvalidOperationException("未连接设备，无法发送");

            // 防止 message 为 null
            message ??= string.Empty;

            // 文本转字节并发送
            byte[] data = Encoding.UTF8.GetBytes(message);
            await _stream.WriteAsync(data, 0, data.Length);
            await _stream.FlushAsync();
        }


        // 后台接收循环：读到文本就抛 MessageReceived
        private async Task ReceiveLoopAsync()
        {
            if (_stream is null) return;

            byte[] buffer = new byte[1024];

            while (_isConnected)
            {
                int read = await _stream.ReadAsync(buffer, 0, buffer.Length);

                // read=0 代表对端关闭连接
                if (read <= 0)
                {
                    await Disconnect();
                    break;
                }

                string text = Encoding.UTF8.GetString(buffer, 0, read);

                // 通知外层“收到消息”
                MessageReceived?.Invoke(this, text);
            }
        }

    }
}


