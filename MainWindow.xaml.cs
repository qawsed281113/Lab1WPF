using Microsoft.Win32;
using System.IO;          
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;
using MessageBox = System.Windows.Forms.MessageBox;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;

namespace Lab1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string currentFilePath = null;
        public MainWindow()
        {
            InitializeComponent();
        }
        // новий файл 
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            textBox1.Document.Blocks.Clear();
            textBox1.Document.Blocks.Add(new Paragraph(new Run("New file")));
            currentFilePath = null;
        }
        // відкрити файл 
        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                currentFilePath = openFileDialog.FileName;
                string text = File.ReadAllText(currentFilePath);
                textBox1.Document.Blocks.Clear(); 
                textBox1.Document.Blocks.Add(new Paragraph(new Run(text)));
            }
        }
        // зберегти файл 
        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveAs();
            }
            else
            {
                TextRange range = new TextRange(textBox1.Document.ContentStart, textBox1.Document.ContentEnd);

                File.WriteAllText(currentFilePath, range.Text);
            }
        }
        // додатковий метод  збереження як 
        private void SaveAs()
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (saveFileDialog.ShowDialog() == true)
            {
                // FIX: Update the global variable with the path chosen by the user
                currentFilePath = saveFileDialog.FileName;

                TextRange textRange = new TextRange(textBox1.Document.ContentStart, textBox1.Document.ContentEnd);
                string text = textRange.Text;

                File.WriteAllText(currentFilePath, text);
            }
        }
        // вихід 
        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        // жирний шрифт 
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selection = textBox1.Selection;

            object weight = selection.GetPropertyValue(TextElement.FontWeightProperty);

            if (weight != DependencyProperty.UnsetValue && (FontWeight)weight == FontWeights.Bold)
            {
                selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
            }
            else
            {
                selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
            }

            textBox1.Focus();
        }
        // курсив 
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var selection = textBox1.Selection;
            object style = selection.GetPropertyValue(TextElement.FontStyleProperty);

            if (style != DependencyProperty.UnsetValue && (System.Windows.FontStyle)style == FontStyles.Italic)
            {
                selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
            }
            else
            {
                selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Italic);
            }
            textBox1.Focus();
        }
        // підкреслення 
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var selection = textBox1.Selection;
            object decoration = selection.GetPropertyValue(Inline.TextDecorationsProperty);

            if (decoration != DependencyProperty.UnsetValue && decoration == TextDecorations.Underline)
            {
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
            }
            else
            {
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
            }
            textBox1.Focus();
        }
    }
}