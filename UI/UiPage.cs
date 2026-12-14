using System;
using System.Drawing;
using System.Windows.Forms;
using PymeSoft.UI.Controls;

namespace PymeSoft.UI
{
    /// <summary>
    /// Formulario base con encabezado, botón Volver y área de contenido.
    /// Unifica la ubicación de títulos, acciones y el orden de tabulación.
    /// </summary>
    public class UiPage : Form
    {
        public Panel HeaderPanel { get; private set; }
        public Panel Content { get; private set; }
        public FlowLayoutPanel HeaderActions { get; private set; }
        public UiButton BackButton { get; private set; }
        public Label TitleLabel { get; private set; }
        public Label SubtitleLabel { get; private set; }

        public UiPage()
        {
            Text = PymeSoft.AppConfig.NombreProducto;
            Ui.AplicarIcono(this);
            BackColor = Theme.Fondo;
            Font = Theme.Cuerpo;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 700);
            MinimumSize = new Size(960, 620);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            KeyPreview = true;
            DoubleBuffered = true;

            HeaderPanel = new Panel();
            HeaderPanel.Dock = DockStyle.Top;
            HeaderPanel.Height = 86;
            HeaderPanel.BackColor = Theme.Fondo;
            HeaderPanel.Padding = new Padding(24, 14, 24, 8);
            HeaderPanel.TabIndex = 0;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 3;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            BackButton = Ui.Boton("Volver", UiButtonKind.Ghost, Icons.Volver);
            BackButton.AlinearIzquierda = true;
            BackButton.Size = new Size(96, 38);
            BackButton.Margin = new Padding(0, 6, 16, 0);
            BackButton.Anchor = AnchorStyles.Left;
            BackButton.TabIndex = 0;
            BackButton.Click += delegate { Close(); };

            Panel titlePanel = new Panel();
            titlePanel.Dock = DockStyle.Fill;
            titlePanel.BackColor = Color.Transparent;

            TitleLabel = Ui.Texto(string.Empty, Theme.Titulo, Theme.Texto);
            TitleLabel.Location = new Point(0, 5);
            TitleLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            SubtitleLabel = Ui.Texto(string.Empty, Theme.Cuerpo, Theme.TextoSecundario);
            SubtitleLabel.Location = new Point(0, 38);
            SubtitleLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            titlePanel.Controls.Add(SubtitleLabel);
            titlePanel.Controls.Add(TitleLabel);

            HeaderActions = new FlowLayoutPanel();
            HeaderActions.Dock = DockStyle.Fill;
            HeaderActions.FlowDirection = FlowDirection.RightToLeft;
            HeaderActions.WrapContents = false;
            HeaderActions.AutoSize = true;
            HeaderActions.BackColor = Color.Transparent;
            HeaderActions.Padding = new Padding(0);
            HeaderActions.Margin = new Padding(0);

            layout.Controls.Add(BackButton, 0, 0);
            layout.Controls.Add(titlePanel, 1, 0);
            layout.Controls.Add(HeaderActions, 2, 0);
            HeaderPanel.Controls.Add(layout);

            Content = new Panel();
            Content.Dock = DockStyle.Fill;
            Content.BackColor = Theme.Fondo;
            Content.Padding = new Padding(24, 6, 24, 24);
            Content.TabIndex = 1;

            Controls.Add(Content);
            Controls.Add(HeaderPanel);
        }

        public void SetHeader(string title, string subtitle)
        {
            TitleLabel.Text = title;
            SubtitleLabel.Text = subtitle;
            Text = title + " · " + PymeSoft.AppConfig.NombreProducto;
        }
    }
}
