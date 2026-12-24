# STMS 仓库温度监控管理系统

基于 C# WinForms 与 SQL Server 的仓库温度监控上位机系统。采用三层架构（UI/BLL/DAL），结合 SqlSugar ORM、SunnyUI 控件库和 Modbus TCP 通信，实现仓库、分区、产品、入库及温度监控管理。

## 技术栈

- C# / .NET Framework 4.8
- WinForms + SunnyUI
- SQL Server + SqlSugar
- NModbus4（Modbus TCP）
- 三层架构：UI / BLL / DAL
- 配置文件：App.config

## 功能模块

- 用户登录、注册、在线/离线状态管理
- 仓库管理：增删改查、软删除、恢复、批量删除、关联分区校验
- 仓库分区管理：联表查询、温度上下限、状态显示、事务联动仓库分区数
- 产品管理：增删改查、编码唯一校验、库存/入库记录删除校验
- 产品入库：产品库存列表、入库记录、入库事务（库存累加/新增 + 流水记录）
- 仓库温控：分区温度卡片、动态温度计液柱、状态颜色、自动/手动检测、异常升温/降温调节
- Modbus TCP 读写：支持有符号寄存器、放大 10 倍存储、按分区寄存器地址读写

## 项目结构

```text
STMS
├─ STMS.Models       实体类、视图模型、枚举
├─ STMS.DAL          数据访问层（SqlSugar、事务、联表查询）
├─ STMS.BLL          业务逻辑层
├─ STMS.STMSApp      WinForms 界面层
└─ Common            公共工具类（数据库助手、弹窗、Modbus 等）
```

## 界面预览

### 登录界面
![登录界面](images/login.png)

### 仓库管理
![仓库管理](images/store.png)

### 仓库分区
![仓库分区](images/region.png)

### 产品管理
![产品管理](images/product.png)

### 产品入库
![产品入库](images/instore.png)

### 仓库温控
![仓库温控](images/temp.png)

### 温度调节
![温度调节](images/adjust.png)