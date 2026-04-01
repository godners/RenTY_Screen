using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RTYS
{
    internal partial class WinScreen : Form
    {
        private readonly ComponentResourceManager CRM = new ComponentResourceManager(typeof(WinScreen));
        private String RES(String Name) => CRM.GetObject(Name).ToString();
        internal WinScreen() { SuspendLayout(); IFM(); ELT(ILT); SLT(); ELD(ILD); SLD(); ResumeLayout(false); }
        private readonly Size FSS = new Size(298, 143), FHS = new Size(298, 168),
            LTS = new Size(192, 17), LDS = new Size(32, 17);
        private readonly Point[] PLT = new Point[] { new Point(53, 13), new Point(13, 13), new Point(253, 13) };
        private Point PLD(Int32 R, Int32 C) => new Point(13 + 40 * C, 38 + 25 * R);
        private DateTime DTNow; private Int32 R, C, D, T; private String DD;
        private readonly Color CB = Color.Black, CW = Color.White, CR = Color.Red;
        private readonly Font FFT = new Font("Cascadia Mono", 9.75F);
        private readonly Label[,] LD = (Label[,])Array.CreateInstance(typeof(Label), 5, 7);
        private readonly Label[] LT = new Label[3]; private readonly Timer Ticker = new Timer();
        private String DC => DTNow.ToString(RES("DTF"));
        private void IFM()
        {
            Ticker.Interval = 10; Ticker.Tick += new EventHandler(OTK); Ticker.Enabled = true;
            AutoValidate = 0; BackColor = CW; ForeColor = CB; DoubleBuffered = true; FormBorderStyle = 0;
            Size = FHS; Icon = (Icon)CRM.GetObject("ICO"); Font = FFT; TopMost = true;
            ImeMode = (ImeMode)3; Name = RES("HTS"); Opacity = 0.85D; Text = RES("HTS"); AME(this);
        }
        private void SLT() { ST0(); LT[1].Text = "SAT"; LT[2].Text = "SUN"; }
        private void ILT()
        {
            LT[T] = new Label {
                TextAlign = (ContentAlignment)32, Parent = this, Location = PLT[T],
                Size = T == 0 ? LTS : LDS, ForeColor = T == 0 ? CR : CB, BackColor = CW
            }; AME(LT[T]);            
        }
        private void ILD()
        {
            LD[R, C] = new Label {
                Location = PLD(R, C), Size = LDS, TextAlign = (ContentAlignment)32,
                ForeColor = CB, BackColor = CW, Parent = this, Text = String.Empty
            }; AME(LD[R, C]);
        }
        private void ELD(Action A) { for (R = 0; R < 5; R++) for (C = 0; C < 7; C++) A(); }
        private void ELT(Action A) { for (T = 0; T < 3; T++) A(); }
        private MouseEventHandler MED => new MouseEventHandler(OnMouseDown);
        private MouseEventHandler MEM => new MouseEventHandler(OnMouseMove);
        private MouseEventHandler MEU => new MouseEventHandler(OnMouseUp);
        private MouseEventHandler MEW => new MouseEventHandler(OnMouseWheel);
        private MouseEventHandler MEC => new MouseEventHandler(OnMouseClick);
        private void AME(Control C)
        { C.MouseDown += MED; C.MouseMove += MEM; C.MouseUp += MEU; C.MouseWheel += MEW; C.MouseClick += MEC; }
        private void CLD() { LD[R, C].Text = String.Empty; LD[R, C].Visible = false; DLD(); }
        private Int32 DTY => DTNow.Year; private Int32 DTM => DTNow.Month;
        private Int32 MDN => DateTime.DaysInMonth(DTY, DTM);
        private DateTime MID(Int32 D) => new DateTime(DTY, DTM, D);
        private Boolean ITD => D == DTNow.Day;
        private void SLD()
        {
            if (DC == DD) return; DD = DC; ELD(CLD); R = 0;
            for (D = 1; D <= MDN; D++)
            {
                C = (Int32)MID(D).DayOfWeek; LD[R, C].Text = $"{D:00}";
                if (ITD) LLD(); LD[R, C].Visible = true; if (C == 6) R = ++R % 5;
            }
            Size = LD[4, 0].Visible ? FHS : FSS;
        }
        private void LLD() { LD[R, C].ForeColor = CW; LD[R, C].BackColor = CR; }
        private void DLD() { LD[R, C].ForeColor = CB; LD[R, C].BackColor = CW; }
        private void OTK(Object O, EventArgs E) { DTNow = DateTime.Now; ST0(); SLD(); }
        private void ST0() => LT[0].Text = $"[{DTNow.ToString(RES("LTF"))}]";
    }
}
