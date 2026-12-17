using Infragistics.Documents.RichText;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KB6400_SampleApp1
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 画像用のRunNodeを追加するParagraphNodeを作成し、XamRichTextEditorに追加する。
            ParagraphNode pn = new ParagraphNode();
            xamRichTextEditor1.Document.RootNode.Body.ChildNodes.Add(pn);

            // 画像用のRunNodeを作成し、PargraphNodeに追加する。
            RunNode rn = new RunNode();
            pn.ChildNodes.Add(rn);

            // 表示する画像を読み込み、ImageNodeに設定する。
            RichTextImage rtImage = RichTextImage.CreateFrom(@".\Images\BlueStar.png");
            ImageNode imgNode = new ImageNode();
            imgNode.Image = rtImage;

            // ImageNodeを画像用のRunNodeに追加する。
            rn.ChildNodes.Add(imgNode);
        }
    }
}
