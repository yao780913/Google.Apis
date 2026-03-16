# Google Geocoding API - 地址轉經緯度

透過 Google Geocoding API，輸入地址取得對應的經緯度座標。

## 前置準備

### 1. 建立 Google Cloud 專案

1. 前往 [Google Cloud Console](https://console.cloud.google.com/)
2. 點擊上方的專案選單 → **新增專案**
3. 輸入專案名稱，點擊**建立**

### 2. 啟用 Geocoding API

1. 在 Google Cloud Console 左側選單，進入 **API 和服務** → **程式庫**
2. 搜尋 **Geocoding API**
3. 點擊進入後按下**啟用**

### 3. 建立 API Key

1. 進入 **API 和服務** → **憑證**
2. 點擊**建立憑證** → **API 金鑰**
3. 複製產生的 API Key
4. （建議）點擊**限制金鑰**，將 API 限制設為僅允許 **Geocoding API**

### 4. 設定帳單

Geocoding API 需要啟用帳單帳戶才能使用：

1. 進入 **帳單** 頁面，綁定信用卡
2. Google 提供每月 $200 美元的免費額度（約可查詢 40,000 次）

## 使用方式

1. 使用 .NET User Secrets 設定 API Key（不會進版控）：

   ```bash
   cd Google.GeoApi
   dotnet user-secrets set "GoogleApi:Key" "你的_API_KEY"
   ```

   驗證是否設定成功：

   ```bash
   dotnet user-secrets list
   ```

2. 執行程式：

   ```bash
   dotnet run --project Google.GeoApi
   ```

3. 輸入地址即可取得經緯度：

   ```
   請輸入地址: 台北101
   地址: No. 7, Section 5, Xinyi Rd, Xinyi District, Taipei City, Taiwan 110
   緯度: 25.0339639
   經度: 121.5644722
   ```

## 專案結構

```
Google.GeoApi/
├── Program.cs                       # 主程式進入點
├── Models/
│   └── GeocodeResponse.cs           # API 回應模型
└── Services/
    └── GeocodingService.cs          # Geocoding API 呼叫邏輯
```

## 注意事項

- API Key 透過 .NET User Secrets 管理，不會進入版本控制
- Geocoding API 有使用量限制，詳見 [Google 官方定價](https://developers.google.com/maps/documentation/geocoding/usage-and-billing)
