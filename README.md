# TurnBasedRPG_Practice

回合制 RPG 练习项目，灵感来源于《仙剑奇侠传3》。

## 功能特点

- ATB（动态时间战斗）行动条系统
- 五灵法阵站位系统（风/雷/水/火/土），暂无功能
- 回合制战斗（法术 + 物品 + 普攻 + 防御 + 逃跑）
- 法术领悟系统（通过使用次数学习新技能）
- 人物，装备和背包系统
- 传送门场景切换
- 存档/读档系统（暂不稳定）
- 小怪 + Boss（带对话）
- 小地图旋转
- 商店买卖系统
- 带进度条的加载界面
- 大地图宝箱
  
## 开发环境

- Unity 2020.3.48f1c1

## 项目说明

本仓库仅包含脚本代码。

## 操作说明

- **大地图**：WASD 移动，鼠标点击地面可移动（nav）
- **相机**：滚轮滑动旋转
- **互动**：靠近 NPC聊天按 F 键
- **背包**：点击右上角头像打开
- **战斗**：行动条满后选择指令

## 代优化

- boss脚下石头collider丢失
- 部分场景切换后小怪重生逻辑待优化
- 敌人法术无法被打断

## 截图

| 游戏界面 | 迷宫场景 |
|:---:|:---:|
| ![game](Screenshots/game.png) | ![migong](Screenshots/migong.png) |

| 法术释放 | 物品使用 |
|:---:|:---:|
| ![skill](Screenshots/skill.png) | ![item](Screenshots/item.png) |

| 战斗指令 | 宝箱系统 |
|:---:|:---:|
| ![command](Screenshots/commad.png) | ![chest](Screenshots/chest.png) |

| 对话系统 | 商店系统 |
|:---:|:---:|
| ![dialogue](Screenshots/dialogue.png) | ![shop](Screenshots/shop.png) |
