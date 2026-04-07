# AABtoAPKToolWinFormApp

這是一個以 Windows Forms 開發的桌面工具，用來將 Android App Bundle 檔案轉換為可直接安裝的 APK。

工具會呼叫 Java 執行 bundletool，先產生 .apks 檔，再自動解壓並取出 universal.apk，最後重新命名為與原始 AAB 同名的 .apk。

## 功能說明

- 提供圖形化介面輸入 Java 路徑、bundletool 路徑與 AAB 檔案路徑
- 執行 bundletool build-apks 產生 universal APK
- 自動解壓 .apks 並輸出最終 .apk 檔
- 自動清除轉換過程中的暫存檔案

## 執行環境

- Windows
- .NET Framework 4.6.2
- Java 11 或可執行 bundletool 的相容版本
- bundletool JAR 檔

Java 可至下列官方網站下載：

- https://www.oracle.com/java/technologies/downloads/
- https://adoptium.net/

bundletool 可至官方 GitHub Releases 下載：

- https://github.com/google/bundletool/releases

## 安裝前準備

1. 安裝 Java，並確認可取得 java.exe 完整路徑。
2. 下載 bundletool 的最新版或指定版本 JAR 檔。
3. 將 Java 與 bundletool 路徑填入 AABtoAPKToolWinFormApp/App.config，或在程式畫面中直接輸入。

## 專案結構

- AABtoAPKToolWinFormApp.sln：Visual Studio Solution
- AABtoAPKToolWinFormApp/AABtoAPKToolWinFormApp.csproj：WinForms 專案檔
- AABtoAPKToolWinFormApp/Form1.cs：主要轉換邏輯
- AABtoAPKToolWinFormApp/Form1.Designer.cs：畫面配置
- AABtoAPKToolWinFormApp/App.config：Java 與 bundletool 預設路徑設定

## 設定方式

可在 AABtoAPKToolWinFormApp/App.config 中設定預設工具路徑：

```xml
<appSettings>
	<add key="JavaPath" value="C:\Program Files\Java\jdk-11.0.2\bin\java.exe" />
	<add key="BundleToolPath" value="D:\AABtoAPKTool\bundletool-all-1.17.0.jar" />
</appSettings>
```

欄位說明：

- JavaPath：java.exe 的完整路徑
- BundleToolPath：bundletool JAR 檔完整路徑

## 使用方式

1. 使用 Visual Studio 開啟 AABtoAPKToolWinFormApp.sln。
2. 建置並執行專案。
3. 確認畫面中的 Java Path 與 Bundle Tool Path 正確。
4. 在 AAB Path 欄位輸入要轉換的 AAB 檔案完整路徑。
5. 按下「轉換」。
6. 等待程式顯示「APK 生成成功」。

## 輸出結果

- 會先在 AAB 所在目錄產生同名 .apks 檔
- 程式會自動解壓並擷取 universal.apk
- 最終輸出檔名為與原始 AAB 同名的 .apk
- 成功後會刪除 .apks、toc.pb 與解壓出的 universal.apk

範例：

- 輸入：C:\Packages\demo.aab
- 輸出：C:\Packages\demo.apk

## 注意事項

- 若 Java 路徑、bundletool 路徑或 AAB 檔不存在，程式會跳出提示訊息
- 此工具使用 bundletool 的 universal 模式，適合快速產出通用 APK，不適用於需要依裝置條件拆分 APK 的情境
- 若 bundletool 執行失敗，錯誤訊息會顯示於對話框

## 建置方式

可使用 Visual Studio 2019 或相容版本開啟並建置。

也可使用 MSBuild：

```powershell
msbuild AABtoAPKToolWinFormApp.sln /p:Configuration=Debug
```

## 已知限制

- 目前未提供檔案選擇器，需手動輸入路徑
- 目前未將使用者輸入的新路徑回寫到設定檔
- 僅支援單一 AAB 檔案逐次轉換