# 1151VR-HW7-412262448-YCH

1.	專案截圖

<img width="865" height="486" alt="image" src="https://github.com/user-attachments/assets/c0b17e26-18dc-4186-aa5e-e702df5156b7" />

 

2.	github連結
https://github.com/Yen-Chen-Huang/1151VR-HW7-412262448-YCH


3.	youtube連結
https://youtu.be/e9JZJ8ei0Nk


4. 說明製作流程和相關操作

•	建立 3D 專案並設定攝影機視角

•	建立 3D 角色並設定左右移動控制（AD/左右按鍵），加上 Collider 與 Rigidbody

•	製作金幣（1000元）、銀幣（100元）、銅幣（10元）三種 3D 模型與 Prefab，並確認外層根物件的旋轉角度（例如轉 90 度）存回 Prefab

•	碰撞元件設定：掉落物 Prefab 加上 Collider與 Rigidbody，角色加上對應 Collider 與 Rigidbody

•	新增 FallingItem 腳本並掛到三種硬幣 Prefab 上，實作往下掉落、掉出下緣Destroy，以及碰到角色時通知 Director 加分並銷毀

•	建立 CoinFactory 腳本並掛到場景物件，設定 Interval、各幣種 Speed 與出現 Rate、隨機 X 位置，並在 Instantiate 時保留 Prefab 原本旋轉角度（prefab.transform.rotation）

•	建立 UI Canvas與文字元件，包含所持金錢數 Money 與倒數時間 Timer

•	 撰寫並掛載 GameDirector 腳本，負責倒數計時、接收加分通知更新 UI，以及時間結束後停止生成與遊戲流程

•	更新CoinFactory腳本，調整落下 coin的角度
