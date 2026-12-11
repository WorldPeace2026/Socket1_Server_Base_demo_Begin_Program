# 🖥️ TLV-TcpServer — 支持多会话路由与死链自动回收的 C# TCP 通信服务端

[![C#](https://img.shields.io/badge/Language-C%23%20WinForms-512BD4?style=flat-square&logo=dotnet)](https://github.com/WorldPeace2026/Socket1_Server_Base_demo_Begin_Program)
[![Architecture](https://img.shields.io/badge/Architecture-Multi--Client%20Session%20Pool-0A66C2?style=flat-square)](https://github.com/WorldPeace2026/Socket1_Server_Base_demo_Begin_Program)
[![Companion](https://img.shields.io/badge/Companion%20Client-TLV--TcpCLient-2EA44F?style=flat-square)](https://github.com/WorldPeace2026/TLV-TcpCLient)

本项目是基于 **C# WinForms** 开发的 **多客户端并发 TCP 通信服务端**，与配套客户端 [TLV-TcpCLient](https://github.com/WorldPeace2026/TLV-TcpCLient) 采用统一的 **`1B Type + 4B Length + N Bytes Payload`** 二进制 TLV 帧协议，实现了会话字典管理、粘包/半包循环拆帧、定向消息与文件下发，以及基于心跳超时的死链自动清理（Reaper Timer）。

---

## ✨ 服务端核心能力

- **多客户端并发会话池**：维护客户端端点（`IP:Port`）到活动连接会话与最后活跃时间戳的字典映射，实时刷新在线终端列表。
- **后台死链巡检与回收（Reaper Timer）**：定时扫描所有在线会话的最后心跳时间（监听客户端 `0x99` 心跳帧），自动剔除拔网线、进程强退等异常断连死链并释放 Socket 句柄资源。
- **TLV 二进制帧封装与拆包**：严格按照 5 字节定长帧头切片还原应用层数据包，彻底消除高并发场景下的 TCP 粘包与半包截断问题。
- **定向单播、文件下发与交互指令**：支持向指定在线客户端发送文本消息（`0x01`）、读取本地大文件封装二进制帧下发（`0x02`）及远程窗口提醒指令。

---

## 📐 协议帧结构

```text
+---------------+-----------------------+----------------------------------+
|  Head (1 Byte)|   Length (4 Bytes)    |        Payload (N Bytes)         |
|  0x01 / 0x02  |  Int32 Little-Endian  |  GBK Text or Binary File Stream  |
+---------------+-----------------------+----------------------------------+
```

- **`0x01`**：文本消息帧
- **`0x02`**：文件二进制载荷帧
- **`0x99`**：客户端 3 秒周期心跳保活帧（服务端收到后刷新该会话 `LastActiveTime`）

---

## 🚀 编译与联调

1. 克隆本仓库与配套客户端：
   ```bash
   git clone https://github.com/WorldPeace2026/Socket1_Server_Base_demo_Begin_Program.git
   git clone https://github.com/WorldPeace2026/TLV-TcpCLient.git
   ```
2. 使用 **Visual Studio 2019 / 2022** 打开 `WindowsFormsApp1.sln` 并启动服务端监听。
3. 启动一个或多个 `TLV-TcpCLient` 客户端接入服务端，即可进行多客户端并发通信、断网死链回收与 Wireshark 抓包校验。
