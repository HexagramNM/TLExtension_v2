# TLExtension v2

## 概要

<img src="Doc/TLExtension_v2.png" alt="Doc/TLExtension_v2.png" width="30%">

2020年にXamarin.Formsで作成したAndroid向けアプリ「TLExtension」を、機能を整理したうえで、現行の.NET MAUIを用いて作り直したアプリケーションです。

- 追加した機能
    - 表示するブラウザ版SNSを切り替えるタブを追加
    - Chromeなどの別アプリでSNSのリンクを開く際にTLExtensionを開く設定を追加

- 変更した機能
    - SNSを表示するページを共通のクラス `BrowserPage` で管理するように変更
        - `BrowserPage` をSNSに合わせて設定し、 `AppShell.xaml.cs` に追加してビルドすることで、簡単にSNSのタブを追加できます。
    - ReloadボタンやCopy URLボタンを上部の▼ボタンから引き出せるドロワーに収納
    - 画像保存はボタンからではなく、画像を長押しした際に表示されるメニューから行えるように変更

- 削除した機能
    - Twitter API (現X API)の連携機能
        - サードパーティ製アプリの締め出しや有料化の影響
    - ページへのJavaScript埋め込み機能
        - JavaScriptで追加した機能をほとんど使わなくなったため
    - 動画保存機能
        - ブラウザ版Twitterで動画をダウンロードできなくなったため

## 導入方法（Visual Studio 2022使用）

1. Visual Studio Installerで「.NET マルチプラットフォームアプリのUI開発」にチェックを入れ、.NET MAUIの開発環境を導入します。

2. `TLExtension.sln` を開き、ビルドします。

3. デバッグ実行すると、デフォルトではAndroidエミュレーターで確認できます。実機にインストールする場合はUSBデバッグを有効にした実機をUSBケーブルで接続し、Visual StudioでAndroid実機を選択した状態で「ソリューションの配置」を実行します。

## SNSタブの追加方法

1. `AppShell.xaml.cs` にある `AppShell` クラスのコンストラクタで以下のような `ShellContent` を作成します。

    ``` C#
    ShellContent twitterTab = new ShellContent {
        Title = "Twitter", //SNSに応じて変更
        Icon = new FontImageSource
        {
            FontFamily = "OpenSansSemibold",
            Glyph = "tw", //SNSに応じて変更
            Size = 30
        },
        Content = new BrowserPage
        {
            CurrentSource = "https://x.com/explore", //SNSに応じて変更
            Domain = "x.com" //SNSに応じて変更
        }
    };
    ```

2. `AppShell` クラスのコンストラクタの最後で、 `MainTab` に1で作った `ShellContent` を追加します。

    ``` C#
    MainTab.Items.Add(twitterTab);
    ```

3. `Platforms/Android/MainActivity.cs`にある `MainActivity` クラスに `IntentFilter` 属性を追加します。

    ``` C#
    [IntentFilter(
        new string[] { Intent.ActionView },
        Categories = new[] {Intent.CategoryDefault, Intent.CategoryBrowsable},
        DataScheme = "https",
        DataHost = "x.com")] // DataHostはSNSに応じて変更
    ```

## リンクをTLExtensionで開くための設定

※ Android 16で確認しております。バージョンによってずれがある可能性があります。

<img src="Doc/LinkSetting.png" alt="Doc/LinkSetting.png" width="30%">

1. Android実機のTLExtensionを長押しするとメニューが表示されます。「アプリの情報」をタップして設定ページを表示します。

2. 設定ページ内の「デフォルトで開く」をタップし、表示された画面で「このアプリで開くリンク」の「+ リンクを追加」をタップします。

3. 上のような画面が表示されます。表示されたすべてのリンクにチェックを付けて閉じます。

これでChromeなどの他のアプリでSNSのページを表示すると、TLExtensionで自動的に開くようになります。
