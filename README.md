# StarDock 星栈

Windows 桌面代理客户端项目。当前版本为初始界面骨架，尚未接入 Xray-core。

## 构建

使用 .NET 8 SDK 在 Windows 上构建：

```powershell
dotnet publish src/StarDock/StarDock.csproj -c Release -r win-x64 --self-contained true
```

首版目标是 Windows 10/11 x64。
