using dome1.Service;
using dome1.Service.Implemetations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices; // CallerMemberName 在这里
using System.Text;
using System.Collections.ObjectModel;
using System.Windows;


namespace dome1.ViewModel
{

    //INotifyPropertyChanged  告诉 WPF 界面“某个属性值变了，请刷新显示”。
    public class MainViewModel : INotifyPropertyChanged
    {

        // 通讯服务实例
        private readonly IDeviceCommService _commService;

        // IP 输入框绑定值
        private string _ip = "127.0.0.1";

        // 端口输入框绑定值（先用字符串，后面连接时再转 int）
        private string _port = "8192";

        // 是否连接
        private bool _isConnected;

        // 状态文本（显示在界面上）
        private string _connectionStatusText = "未连接";

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            // 创建 TCP 服务
            _commService = new TcpDeviceCommService();

            // 订阅连接状态变化事件
            _commService.ConnectionChanged += (sender, connected) =>
            {
                IsConnected = connected;
                ConnectionStatusText = connected ? "已连接" : "未连接";
            };

            // 订阅“收到消息”事件，把消息追加到日志
            _commService.MessageReceived += (sender, text) =>
            {
                // ReceiveLoop 在后台线程，更新集合要切回 UI 线程
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    Logs.Insert(0, $"已接收: {text}");
                });
            };

        }

        public string Ip
        {
            get => _ip;
            set
            {
                _ip = value;
                OnPropertyChanged();
            }
        }

        public string Port
        {
            get => _port;
            set
            {
                _port = value;
                OnPropertyChanged();
            }
        }

        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                _isConnected = value;
                OnPropertyChanged();
            }
        }

        public string ConnectionStatusText
        {
            get => _connectionStatusText;
            set
            {
                _connectionStatusText = value;
                OnPropertyChanged();
            }
        }
        // 发送框的文本
        private string _sendText = string.Empty;

        // 日志列表（后面给 ListBox 绑定）
        public ObservableCollection<string> Logs { get; } = new ObservableCollection<string>();

        public string SendText
        {
            get => _sendText;
            set
            {
                _sendText = value;
                OnPropertyChanged();
            }
        }


        // 提供给后面的按钮调用（先有方法，下一步再做命令）
        public async Task ConnectAsync()
        {
            // 端口必须是数字
            if (!int.TryParse(Port, out int portNumber))
            {
                Logs.Insert(0, "连接失败: 端口必须是数字");
                throw new Exception("端口必须是数字");
            }

            // 端口范围校验
            if (portNumber < 1 || portNumber > 65535)
            {
                Logs.Insert(0, "连接失败: 端口范围应为 1-65535");
                throw new Exception("端口范围应为 1-65535");
            }

            await _commService.Connect(Ip, portNumber);
        }

        // 提供给后面的按钮调用（先有方法，下一步再做命令）
        public async Task DisconnectAsync()
        {
            await _commService.Disconnect();
        }

        // 发送文本，并记录日志
        public async Task SendAsync()
        {
            // 双保险：即使按钮状态异常，也不允许未连接时发送
            if (!IsConnected)
            {
                Logs.Insert(0, "发送失败: 当前未连接");
                throw new InvalidOperationException("当前未连接");
            }

            // 空消息不发送，避免看起来像“自动发送默认值”
            if (string.IsNullOrWhiteSpace(SendText))
            {
                Logs.Insert(0, "发送失败: 发送内容不能为空");
                throw new InvalidOperationException("发送内容不能为空");
            }

            await _commService.Send(SendText);
            Logs.Insert(0, $"已发送: {SendText}");
        }


        // 属性变化通知
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
