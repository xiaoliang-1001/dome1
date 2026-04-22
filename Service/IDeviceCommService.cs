using System;
using System.Collections.Generic;
using System.Text;

namespace dome1.Service
{
    public interface IDeviceCommService
    {
        // 设备通讯接口：定义最基础的 5 个能力
       
            // 当前连接状态（true=已连接，false=未连接）
            bool IsConnected { get; }

            // 连接状态变化事件（参数：true/false）
            event EventHandler<bool>? ConnectionChanged;

            // 连接设备
            Task Connect(string ip, int port);

            // 断开设备
            Task Disconnect();

            // 发送文本消息
            Task Send(string message);

            // 收到设备返回消息时触发
            event EventHandler<string>? MessageReceived;
      

    }
}
