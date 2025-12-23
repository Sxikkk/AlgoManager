using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using ComboBox = System.Windows.Controls.ComboBox;
using DataFormats = System.Windows.DataFormats;
using FontFamily = System.Drawing.FontFamily;
using FontStyle = System.Windows.FontStyle;
using TextDataFormat = System.Windows.TextDataFormat;

namespace practiciAlgo.Windows.WpfProcessor;

public partial class TextProcessorWpf : Window
{
    public TextProcessorWpf()
    {
        InitializeComponent();
    }

    private void Bold_Click(object sender, RoutedEventArgs e)
    {
        EditingCommands.ToggleBold.Execute(null, Editor);
        Editor.Focus();
    }

    private void Italic_Click(object sender, RoutedEventArgs e)
    {
        EditingCommands.ToggleItalic.Execute(null, Editor);
        Editor.Focus();
    }

    private void Underline_Click(object sender, RoutedEventArgs e)
    {
        EditingCommands.ToggleUnderline.Execute(null, Editor);
        Editor.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Rich Text Format (*.rtf)|*.rtf",
        };

        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
        {
            return;
        }

        TextRange range = new(
            Editor.Document.ContentStart,
            Editor.Document.ContentEnd
        );

        try
        {
            using FileStream fs = new FileStream(dialog.FileName, FileMode.Create);
            range.Save(fs, DataFormats.Rtf);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Rich Text Format (*.rtf)|*.rtf",
        };

        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
        {
            return;
        }

        TextRange range = new(
            Editor.Document.ContentStart,
            Editor.Document.ContentEnd
        );

        try
        {
            using FileStream fs = new FileStream(dialog.FileName, FileMode.Open);
            range.Load(fs, DataFormats.Rtf);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
    }

    private void SetFontSize(double size)
    {
        if (Editor.Selection.IsEmpty)
            return;

        Editor.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, size);
        Editor.Focus();
    }

    private void SetFontFamily(string? fontFamily)
    {
        if (Editor.Selection.IsEmpty)
            return;

        if (fontFamily == null) return;
        Editor.Selection.ApplyPropertyValue(TextElement.FontFamilyProperty, fontFamily);
        Editor.Focus();
    }
    
    private void SetTextColor(Color color)
    {
        if (Editor.Selection.IsEmpty)
            return;

        Editor.Selection.ApplyPropertyValue(
            TextElement.ForegroundProperty,
            new SolidColorBrush(color)
        );
    }

    private void Selector_FontSizeChange(object sender, SelectionChangedEventArgs e)
    {
        if (((ComboBox)sender).SelectedItem is ComboBoxItem item &&
            double.TryParse(item.Content.ToString(), out double size))
        {
            SetFontSize(size);
        }
    }

    private void Selector_FontFamilyChange(object sender, SelectionChangedEventArgs e)
    {
        if (((ComboBox)sender).SelectedItem is ComboBoxItem item)
            SetFontFamily(item.Content.ToString());
    }

    private void Color_Click(object sender, RoutedEventArgs e)
    {
        if (Editor.Selection.IsEmpty)
            return;

        using var dialog = new ColorDialog();

        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
            return;

        var color = Color.FromArgb(
            dialog.Color.A,
            dialog.Color.R,
            dialog.Color.G,
            dialog.Color.B
        );

        Editor.Selection.ApplyPropertyValue(
            TextElement.ForegroundProperty,
            new SolidColorBrush(color)
        );
    }

}