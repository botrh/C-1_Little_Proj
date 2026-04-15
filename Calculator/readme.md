## 视频教程

1. [程序员教学小白学习编程软件开发](https://www.bilibili.com/video/BV1KN4y1w7VY?spm_id_from=333.788.player.switch&vd_source=e1ba00cba8aebc153e19ed4720740fa5)
2. [小白做软件编程开发项目复杂的计算器 winform C sharp  C#](https://www.bilibili.com/video/BV1gK411X7um/?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48)
3. [小白学习编程第一天做复杂的计算器 winform C# C sharp](https://www.bilibili.com/video/BV1JD4y1r7Ck/?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48)
4. [小白学习软件编程开发复杂计算器winform](https://www.bilibili.com/video/BV1KD4y1r7G7/?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48)
4. [C#winform小白开发计算器很复杂但是很简单程序员教学_哔哩哔哩_bilibili](https://www.bilibili.com/video/BV1me4y1j7sz?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48&spm_id_from=333.788.player.switch)
4. [小白零基础编程学习软件开发计算器_哔哩哔哩_bilibili](https://www.bilibili.com/video/BV1ce4y177AQ?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48&spm_id_from=333.788.videopod.sections)
4. [零基础软件编程开发复杂计算器winformC#_哔哩哔哩_bilibili](https://www.bilibili.com/video/BV19K411Q7oj?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48&spm_id_from=333.788.videopod.sections)
4. [小白学习编程winform C sharp零基础开发计算器_哔哩哔哩_bilibili](https://www.bilibili.com/video/BV1Xd4y117wP?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48&spm_id_from=333.788.player.switch)
4. [小白学编程软件开发第一天做计算器winform_哔哩哔哩_bilibili](https://www.bilibili.com/video/BV1ee4y1m72s?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48&spm_id_from=333.788.videopod.sections)
4. [求大佬给一个算法计算器编程算法winform_哔哩哔哩_bilibili](https://www.bilibili.com/video/BV14t4y1F7SF?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48&spm_id_from=333.788.player.switch)
4. [计算器已经做完了获取软件源码小白学习winform_哔哩哔哩_bilibili](https://www.bilibili.com/video/BV1Ue4y1S735?share_source=copy_web&vd_source=2efb8ff8155ae7f6bcafc4bdf38b2a48&spm_id_from=333.788.videopod.sections)



bug:

- 运算错误
- 除数不能为零



## 解决Windows缩放问题

**步骤**

1. 应用程序清单（app.manifest）：将 dpiAware 配置项设置为 true，开启 DPI 感知能力。
2. 应用配置文件（App.config）：启用 EnableWindowsFormsHighDpiAutoResizing 并设置为 true，支持 WinForms 高 DPI 自动调整。
3. 窗体设计文件（Form1.Designer.cs）：把窗体的 AutoScaleMode 设为 Dpi，基于 DPI 比例自动缩放控件；在 resources.ApplyResources() 方法执行后，调用 PerformAutoScale() 触发自动缩放计算。
4. 资源文件（.resx）：从默认资源文件（Form1.resx）和中文资源文件（Form1.zh-CN.resx）中，删除了硬编码的 ClientSize（窗体客户区大小）配置。

**修复核心逻辑**
删除硬编码的窗体尺寸后，应用不再受固定像素值限制。调用 PerformAutoScale() 时，窗体将根据子控件的缩放尺寸、位置，自动计算并适配所需的整体大小，让 WinForms 的高 DPI 自动缩放功能按预期生效，最终解决布局适配问题。



**参考**

1. https://zhuanlan.zhihu.com/p/128588859
2. https://www.cnblogs.com/LunaNorth/p/19125253/restarting-the-solution-for-blurred-interface-with-100-scale-1tvkpz


