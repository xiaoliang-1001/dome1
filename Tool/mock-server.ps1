[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
chcp 65001 | Out-Null

# 本地 TCP 模拟服务：监听 127.0.0.1:8192
$listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Parse("127.0.0.1"), 8192)
$listener.Start()
Write-Host "模拟服务已启动：127.0.0.1:8192"

while ($true) {
    # 等待客户端连接
    $client = $listener.AcceptTcpClient()
    Write-Host "客户端已连接"

    $stream = $client.GetStream()
    $buffer = New-Object byte[] 1024

    while ($client.Connected) {
        # 读取客户端消息
        $read = $stream.Read($buffer, 0, $buffer.Length)
        if ($read -le 0) { break }

        $text = [System.Text.Encoding]::UTF8.GetString($buffer, 0, $read)
        Write-Host "收到: $text"

        # 回发确认消息
        $replyText = "ACK:$text"
        $replyBytes = [System.Text.Encoding]::UTF8.GetBytes($replyText)
        $stream.Write($replyBytes, 0, $replyBytes.Length)
        $stream.Flush()
    }

    $client.Close()
    Write-Host "客户端断开"
}
