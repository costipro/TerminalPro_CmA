using System.ComponentModel;

namespace TerminalProCmA
{
    public partial class CommandLineControl : UserControl
    {
        public event EventHandler? SendRequested;

        public CommandLineControl()
        {
            InitializeComponent();
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Line index shown on the left side.")]
        [DefaultValue("001")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string LineIndex
        {
            get => lblIndex.Text;
            set => lblIndex.Text = value;
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Checked = append carriage return when sending.")]
        [DefaultValue(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool AppendCr
        {
            get => chkCr.Checked;
            set => chkCr.Checked = value;
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Checked = append line feed when sending.")]
        [DefaultValue(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool AppendLf
        {
            get => chkLf.Checked;
            set => chkLf.Checked = value;
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Backwards-compatible property that controls both CR and LF checkboxes.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool AppendCrLf
        {
            get => AppendCr && AppendLf;
            set
            {
                AppendCr = value;
                AppendLf = value;
            }
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Frame text to be sent on the serial link.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string CommandText
        {
            get => txtCommand.Text;
            set => txtCommand.Text = value;
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Text shown on the send button.")]
        [DefaultValue("Send")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string SendButtonText
        {
            get => btnSend.Text;
            set => btnSend.Text = value;
        }

        [Browsable(false)]
        [Category("TX Frame")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CheckBoxText
        {
            get => $"{chkCr.Text}+{chkLf.Text}";
            set
            {
            }
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Text shown near the CR checkbox.")]
        [DefaultValue("CR")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string CrCheckBoxText
        {
            get => chkCr.Text;
            set => chkCr.Text = value;
        }

        [Browsable(true)]
        [Category("TX Frame")]
        [Description("Text shown near the LF checkbox.")]
        [DefaultValue("LF")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string LfCheckBoxText
        {
            get => chkLf.Text;
            set => chkLf.Text = value;
        }

        private void btnSend_Click(object? sender, EventArgs e)
        {
            SendRequested?.Invoke(this, e);
        }
    }
}
