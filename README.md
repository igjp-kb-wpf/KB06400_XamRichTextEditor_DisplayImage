# XamRichTextEditor 画像を表示させる

XamRichTextEditor に画像を表示するサンプルです。
段落を表す `ParagraphNode`、`RunNode`、画像を表す `ImageNode` をコードで組み立ててドキュメントに追加し、`RichTextImage.CreateFrom` で読み込んだ画像ファイルを表示します。

詳しい解説は、KB 記事「[XamRichTextEditor 画像を表示させる](https://kb.jp.infragistics.com/?p=6400)」を参照してください。

## ポイント

- [MainWindow.xaml.cs](KB6400-SampleApp1/MainWindow.xaml.cs): `Window_Loaded` で `ParagraphNode`、`RunNode`、`ImageNode` を作って入れ子にし、`Images` フォルダーの画像を設定しています。
- [Images/BlueStar.png](KB6400-SampleApp1/Images/BlueStar.png): 表示する画像です。

## 実行方法

Visual Studio でソリューション `KB6400-SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework v4.8 で、Infragistics WPF 20.2 のアセンブリを参照します。これらのアセンブリは NuGet ではなく、Infragistics 製品のインストールによる参照です。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
