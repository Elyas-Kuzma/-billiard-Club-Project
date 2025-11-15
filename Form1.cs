using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billiard_Club
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Tabels = new clsTabels();
            Tabels.Table1 = new clsTable();
            Tabels.Table2 = new clsTable();
            Tabels.Table3 = new clsTable();
            Tabels.Table4 = new clsTable();
            Tabels.Table5 = new clsTable();
            Tabels.Table6 = new clsTable();
            Tabels.Table7 = new clsTable();
            Tabels.Table8 = new clsTable();
        }


        //Variable

        enum enLabelPlayerName: sbyte
        {
            elblPlayersName_Table1, elblPlayersName_Table2, elblPlayersName_Table3, elblPlayersName_Table4,
            elblPlayersName_Table5, elblPlayersName_Table6, elblPlayersName_Table7, elblPlayersName_Table8
        }

        enum enStartButton: sbyte
        {
            ebtnStart_Table1, ebtnStart_Table2, ebtnStart_Table3, ebtnStart_Table4,
            ebtnStart_Table5, ebtnStart_Table6, ebtnStart_Table7, ebtnStart_Table8
        }

        enum enTimeUnit:sbyte
        {

            eSecound,eMinute,eHoure
        }

        class clsTabels
        {
          public  clsTable Table1;
          public  clsTable Table2;
          public  clsTable Table3;
          public  clsTable Table4;
          public  clsTable Table5;
          public  clsTable Table6;
          public  clsTable Table7;
          public  clsTable Table8;
            
        }

        class clsTable
        {

            public strTime Time;
            public bool IsTableAvailable;
            public bool IsStart;
            public bool Pause;
            public bool End;
            public int TotalPrice;

        }

        struct strGameInfo
        {
            public bool ISLightMode;
            public byte PricePerHoure;
        }

        struct strTime
        {
            public byte Secound;
            public byte Minute;
            public byte Houre;
        }

        clsTabels Tabels;
        strGameInfo GameInfo;

        //My Function

        private void ResetBackGroundMode()
        {
            if (!GameInfo.ISLightMode)
            {
                this.BackColor = Color.White;
                GameInfo.ISLightMode = !GameInfo.ISLightMode;
                btnLightMode.BackgroundImage = null;

                btnLightMode.BackgroundImage = Properties.Resources.Moon2;
                btnLightMode.BackColor = Color.Black;

            }
            else
            {
                this.BackColor = Color.Black;
                GameInfo.ISLightMode = !GameInfo.ISLightMode;
                btnLightMode.BackgroundImage = null;

                btnLightMode.BackgroundImage = Properties.Resources.Sun2;
                btnLightMode.BackColor = Color.Yellow;

            }

        }

        private void ResetLabelsWithMode()
        {
            Color LabelsForColor = GameInfo.ISLightMode ? Color.Black : Color.White;
            SetLabelColorsRecursive(this.Controls,LabelsForColor);
        }

        private enLabelPlayerName WichTabel(Panel pnl)
        {
     
            switch (pnl.Name)
            {
                case "panel1":
                    return enLabelPlayerName.elblPlayersName_Table1;

                case "panel2":
                    return enLabelPlayerName.elblPlayersName_Table2;

                case "panel3":
                    return enLabelPlayerName.elblPlayersName_Table3;

                case "panel4":
                    return enLabelPlayerName.elblPlayersName_Table4;

                case "panel5":
                    return enLabelPlayerName.elblPlayersName_Table5;

                case "panel6":
                    return enLabelPlayerName.elblPlayersName_Table6;

                case "panel7":
                    return enLabelPlayerName.elblPlayersName_Table7;

                default:
                    return enLabelPlayerName.elblPlayersName_Table8;
            }

        }

        private void CleartxtAddPlayerText()
        {
            txtAddPlayerName.Clear();

        }

        private void SetLabelPlayerName(enLabelPlayerName Tabel)
        {
            switch(Tabel)
            {
                case enLabelPlayerName.elblPlayersName_Table1:
                        lblPlayersName_Table1.Text = txtAddPlayerName.Text;
                        CleartxtAddPlayerText();          
                    break;

                case enLabelPlayerName.elblPlayersName_Table2:                 
                    lblPlayersName_Table2.Text = txtAddPlayerName.Text;
                    CleartxtAddPlayerText();                
                    break;

                case enLabelPlayerName.elblPlayersName_Table3:                
                        lblPlayersName_Table3.Text = txtAddPlayerName.Text;
                        CleartxtAddPlayerText();
                    break;

                case enLabelPlayerName.elblPlayersName_Table4:                 
                        lblPlayersName_Table4.Text = txtAddPlayerName.Text;
                        CleartxtAddPlayerText();
                    break;

                case enLabelPlayerName.elblPlayersName_Table5:                 
                        lblPlayersName_Table5.Text = txtAddPlayerName.Text;
                        CleartxtAddPlayerText();                 
                    break;

                case enLabelPlayerName.elblPlayersName_Table6:               
                        lblPlayersName_Table6.Text = txtAddPlayerName.Text;
                        CleartxtAddPlayerText();
                    break;

                case enLabelPlayerName.elblPlayersName_Table7:
                        lblPlayersName_Table7.Text = txtAddPlayerName.Text;
                        CleartxtAddPlayerText();
                    break;

                case enLabelPlayerName.elblPlayersName_Table8:
                        lblPlayersName_Table8.Text = txtAddPlayerName.Text;
                        CleartxtAddPlayerText();             
                    break;
            }
        }

        private void SetTableReverse(ref Panel pnl)
        {
            pnl.Tag = "Booking";

            foreach(Control ctr in pnl.Controls)
            {
                if(ctr is Button && ctr.Text == "Start")
                {
                    ctr.Enabled = true;
                    ctr.BackColor = Color.DodgerBlue;

                    SetLabelPlayerName(WichTabel(pnl));
                    break;
                }
            }

        }

        private void AddPlayer()
        {
            if (string.IsNullOrEmpty(txtAddPlayerName.Text))
            {
                MessageBox.Show("Enter a Name");
                return;
            }

            for (int i= this.Controls.Count-1;i>=0;i--)
            {

                if (this.Controls[i] is Panel pnl && pnl.Tag?.ToString() != "Booking")
                {
                    SetTableReverse(ref pnl);
                    return;
                }
            }

            MessageBox.Show("No Table Available");

        }

        private void SetLabelColorsRecursive(Control.ControlCollection controls ,Color color)
        {
            if (!GameInfo.ISLightMode)
            {
                foreach (Control ctr in controls)
                {
                    if (ctr is Label lbl && lbl.Tag?.ToString() != "locked")
                    {
                        lbl.ForeColor = color;
                    }

                    if (ctr.HasChildren)
                    {
                        SetLabelColorsRecursive(ctr.Controls, color);
                    }

                }
            }
            else
            {
                foreach (Control ctr in controls)
                {
                    if (ctr is Label lbl && lbl.Tag?.ToString() != "locked")
                    {
                        lbl.ForeColor = color;
                    }

                    if (ctr.HasChildren)
                    {
                        SetLabelColorsRecursive(ctr.Controls, color);
                    }
                }
            }
        }

        private void UpdateTimeLabel(clsTable Table,Label lbl)
        {
            lbl.Text = $"{Table.Time.Houre.ToString("00")}:{Table.Time.Minute.ToString("00")}:{Table.Time.Secound.ToString("00")}";


        }

        private void UpdateHoure(ref clsTable TableTime)
        {
            TableTime.Time.Houre++;
        }

        private void UpdateMinute(ref clsTable TableTime)
        {
            if (TableTime.Time.Minute >= 59)
            {
                UpdateHoure(ref TableTime);
                TableTime.Time.Minute = 0;
            }
            else
            {
                TableTime.Time.Minute++;
            }
        }

        private void UpdateSecound(ref clsTable TableTime)
        {
            if(TableTime.Time.Secound>=59)
            {
                UpdateMinute(ref TableTime);
                TableTime.Time.Secound = 0;
            }
            else
            {
                TableTime.Time.Secound++;
            }
        }

        private void UpdateTime(ref clsTable TableTime,Label lbl)
        {

            UpdateSecound(ref TableTime);
            UpdateTimeLabel(TableTime, lbl);


        }

        private void UpdateTablesTime()
        {
            if(Tabels.Table1.IsStart)
            {
                UpdateTime(ref Tabels.Table1,lblTime_Table1);
            }

            if (Tabels.Table2.IsStart)
            {
                UpdateTime(ref Tabels.Table2, lblTime_Table2);
            }

            if (Tabels.Table3.IsStart)
            {
                UpdateTime(ref Tabels.Table3, lblTime_Table3);
            }

            if (Tabels.Table4.IsStart)
            {
                UpdateTime(ref Tabels.Table4, lblTime_Table4);
            }

            if (Tabels.Table5.IsStart)
            {
                UpdateTime(ref Tabels.Table5, lblTime_Table5);
            }

            if (Tabels.Table6.IsStart)
            {
                UpdateTime(ref Tabels.Table6, lblTime_Table6);
            }

            if (Tabels.Table7.IsStart)
            {
                UpdateTime(ref Tabels.Table7, lblTime_Table7);
            }

            if (Tabels.Table8.IsStart)
            {
                UpdateTime(ref Tabels.Table8, lblTime_Table8);
            }

        }

        private void EnabledButtonAfterStart(Button Start,Button Pause,Button End)
        {
            Start.Enabled = false;
            Pause.Enabled = true;
            End.Enabled = true;
        }

        private void ChangepbTableBackColor(clsTable Table,PictureBox pb)
        {
            pb.BackColor = (Table.IsStart) ?Color.Green:Color.Yellow;
        }

        private double GetTotalPriceForTable(clsTable Table)
        {
            double hours = 0;

            hours = (double)Table.Time.Secound / 3600.0;
            hours += (double)Table.Time.Minute / 60.0   ;
            hours += (double)Table.Time.Houre;

            return (hours * (double)numericUpDown1.Value);
        }

        private void CalculateTotalPriceForTable(clsTable Table)
        {

            MessageBox.Show($"The Price Is : {GetTotalPriceForTable(Table).ToString("F2")}$","Game Over");

        }

        private void ResetTableButton(clsTable Table,Panel pnl)
        {
            Table.IsStart = false;
            Table.Pause = false;
            Table.End = false;
            enLabelPlayerName tabl = WichTabel(pnl);

            switch(tabl)
            {
                case enLabelPlayerName.elblPlayersName_Table1:
                    btnStart_Table1.Enabled = false;
                    btnPause_Table1.Enabled = false;
                    btnEnd_Table1.Enabled = false;
                    break;

                case enLabelPlayerName.elblPlayersName_Table2:
                    btnStart_Table2.Enabled = false;
                    btnPause_Table2.Enabled = false;
                    btnEnd_Table2.Enabled = false;
                    break;


                case enLabelPlayerName.elblPlayersName_Table3:
                    btnStart_Table3.Enabled = false;
                    btnPause_Table3.Enabled = false;
                    btnEnd_Table3.Enabled = false;
                    break;

                case enLabelPlayerName.elblPlayersName_Table4:
                    btnStart_Table4.Enabled = false;
                    btnPause_Table4.Enabled = false;
                    btnEnd_Table4.Enabled = false;
                    break;

                case enLabelPlayerName.elblPlayersName_Table5:
                    btnStart_Table5.Enabled = false;
                    btnPause_Table5.Enabled = false;
                    btnEnd_Table5.Enabled = false;
                    break;

                case enLabelPlayerName.elblPlayersName_Table6:
                    btnStart_Table6.Enabled = false;
                    btnPause_Table6.Enabled = false;
                    btnEnd_Table6.Enabled = false;
                    break;

                case enLabelPlayerName.elblPlayersName_Table7:
                    btnStart_Table7.Enabled = false;
                    btnPause_Table7.Enabled = false;
                    btnEnd_Table7.Enabled = false;
                    break;

                case enLabelPlayerName.elblPlayersName_Table8:
                    btnStart_Table8.Enabled = false;
                    btnPause_Table8.Enabled = false;
                    btnEnd_Table8.Enabled = false;
                    break;
            }

        }

        private void ResetTabelLabels(clsTable Table, Panel pnl)
        {
            enLabelPlayerName tabl = WichTabel(pnl);


            switch(tabl)
            {
                case enLabelPlayerName.elblPlayersName_Table1:
                    lblPlayersName_Table1.Text = "---";
                    lblTime_Table1.Text = "00:00:00";
                    pbTable1.BackColor = Color.Transparent;
                    btnStart_Table1.BackColor = Color.White;
                    break;

                case enLabelPlayerName.elblPlayersName_Table2:
                    lblPlayersName_Table2.Text = "---"; ;
                    lblTime_Table2.Text = "00:00:00";
                    pbTable2.BackColor = Color.Transparent;
                    btnStart_Table2.BackColor = Color.White;
                    break;


                case enLabelPlayerName.elblPlayersName_Table3:
                    lblPlayersName_Table3.Text = "---"; ;
                    lblTime_Table3.Text = "00:00:00";
                    pbTable3.BackColor = Color.Transparent;
                    btnStart_Table3.BackColor = Color.White;
                    break;

                case enLabelPlayerName.elblPlayersName_Table4:
                    lblPlayersName_Table4.Text = "---"; ;
                    lblTime_Table4.Text = "00:00:00";
                    pbTable4.BackColor = Color.Transparent;
                    btnStart_Table4.BackColor = Color.White;
                    break;

                case enLabelPlayerName.elblPlayersName_Table5:
                    lblPlayersName_Table5.Text = "---"; ;
                    lblTime_Table5.Text = "00:00:00";
                    pbTable5.BackColor = Color.Transparent;
                    btnStart_Table5.BackColor = Color.White;
                    break;

                case enLabelPlayerName.elblPlayersName_Table6:
                    lblPlayersName_Table6.Text = "---"; ;
                    lblTime_Table6.Text = "00:00:00";
                    pbTable6.BackColor = Color.Transparent;
                    btnStart_Table6.BackColor = Color.White;
                    break;


                case enLabelPlayerName.elblPlayersName_Table7:
                    lblPlayersName_Table7.Text = "---"; ;
                    lblTime_Table7.Text = "00:00:00";
                    pbTable7.BackColor = Color.Transparent;
                    btnStart_Table7.BackColor = Color.White;
                    break;

                case enLabelPlayerName.elblPlayersName_Table8:
                    lblPlayersName_Table8.Text = "---"; 
                    lblTime_Table8.Text = "00:00:00";
                    pbTable8.BackColor = Color.Transparent;
                    btnStart_Table8.BackColor = Color.White;
                    break;
            }
        }

        private void ResetTable(clsTable Table, Panel pnl)
        {
            pnl.Tag = "";
            Table.Time.Houre = 0;
            Table.Time.Minute = 0;
            Table.Time.Secound = 0;

            ResetTableButton(Table,pnl);
            ResetTabelLabels(Table,pnl);

        }

        //Design Function 
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblNowTime.Text = DateTime.Now.ToString("hh:mm");
            lblTodayDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            UpdateTablesTime();

        }

        private void btnLightMode_Click(object sender, EventArgs e)
        {
            ResetBackGroundMode();
            ResetLabelsWithMode();
      
        }

        private void Form1_Load(object sender, EventArgs e) 
        {

            btnLightMode.BackgroundImage = Properties.Resources.Sun2;
            this.BackColor = Color.Black;
            btnLightMode.BackColor = Color.Yellow;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddPlayer();
        }

        private void txtAddPlayerName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnAdd.PerformClick();
            }
        }

        private void btnStart_Table1_Click(object sender, EventArgs e)
        {
    
            Tabels.Table1.IsStart = !Tabels.Table1.IsStart;

            ChangepbTableBackColor(Tabels.Table1,pbTable1);
            EnabledButtonAfterStart(btnStart_Table1,btnPause_Table1,btnEnd_Table1);

        }

        private void btnStart_Table2_Click(object sender, EventArgs e)
        {
            Tabels.Table2.IsStart = !Tabels.Table2.IsStart;

            ChangepbTableBackColor(Tabels.Table2, pbTable2);
            EnabledButtonAfterStart(btnStart_Table2, btnPause_Table2, btnEnd_Table2);

        }

        private void btnStart_Table3_Click(object sender, EventArgs e)
        {
            Tabels.Table3.IsStart = !Tabels.Table3.IsStart;

            ChangepbTableBackColor(Tabels.Table3, pbTable3);
            EnabledButtonAfterStart(btnStart_Table3, btnPause_Table3, btnEnd_Table3);
        }

        private void btnStart_Table4_Click(object sender, EventArgs e)
        {
            Tabels.Table4.IsStart = !Tabels.Table4.IsStart;
            
            ChangepbTableBackColor(Tabels.Table4, pbTable4);
            EnabledButtonAfterStart(btnStart_Table4, btnPause_Table4, btnEnd_Table4);

        }

        private void btnStart_Table5_Click(object sender, EventArgs e)
        {
            Tabels.Table5.IsStart = !Tabels.Table5.IsStart;


            ChangepbTableBackColor(Tabels.Table5, pbTable5);
            EnabledButtonAfterStart(btnStart_Table5, btnPause_Table5, btnEnd_Table5);
        }

        private void btnStart_Table6_Click(object sender, EventArgs e)
        {
            Tabels.Table6.IsStart = !Tabels.Table6.IsStart;

            ChangepbTableBackColor(Tabels.Table6, pbTable6);
            EnabledButtonAfterStart(btnStart_Table6, btnPause_Table6, btnEnd_Table6);

        }

        private void btnStart_Table7_Click(object sender, EventArgs e)
        {
            Tabels.Table7.IsStart = !Tabels.Table7.IsStart;

            ChangepbTableBackColor(Tabels.Table7, pbTable7);
            EnabledButtonAfterStart(btnStart_Table7, btnPause_Table7, btnEnd_Table7);

        }

        private void btnStart_Table8_Click(object sender, EventArgs e)
        {
            Tabels.Table8.IsStart = !Tabels.Table8.IsStart;

            ChangepbTableBackColor(Tabels.Table8, pbTable8);
            EnabledButtonAfterStart(btnStart_Table8, btnPause_Table8, btnEnd_Table8);

        }


        //Pause Button
        private void btnPause_Table1_Click(object sender, EventArgs e)
        {
            Tabels.Table1.IsStart = !Tabels.Table1.IsStart;
            ChangepbTableBackColor(Tabels.Table1, pbTable1);

        }

        private void btnPause_Table2_Click(object sender, EventArgs e)
        {
            Tabels.Table2.IsStart = !Tabels.Table2.IsStart;
            ChangepbTableBackColor(Tabels.Table2, pbTable2);

        }

        private void btnPause_Table3_Click(object sender, EventArgs e)
        {
            Tabels.Table3.IsStart = !Tabels.Table3.IsStart;
            ChangepbTableBackColor(Tabels.Table3, pbTable3);

        }

        private void btnPause_Table4_Click(object sender, EventArgs e)
        {
            Tabels.Table4.IsStart = !Tabels.Table4.IsStart;
            ChangepbTableBackColor(Tabels.Table4, pbTable4);

        }

        private void btnPause_Table5_Click(object sender, EventArgs e)
        {
            Tabels.Table5.IsStart = !Tabels.Table5.IsStart;
            ChangepbTableBackColor(Tabels.Table5, pbTable5);

        }

        private void btnPause_Table6_Click(object sender, EventArgs e)
        {
            Tabels.Table6.IsStart = !Tabels.Table6.IsStart;
            ChangepbTableBackColor(Tabels.Table6, pbTable6);

        }

        private void btnPause_Table7_Click(object sender, EventArgs e)
        {
            Tabels.Table7.IsStart = !Tabels.Table7.IsStart;
            ChangepbTableBackColor(Tabels.Table7, pbTable7);

        }

        private void btnPause_Table8_Click(object sender, EventArgs e)
        {
            Tabels.Table8.IsStart = !Tabels.Table8.IsStart;
            ChangepbTableBackColor(Tabels.Table8, pbTable8);

        }


        //End Button 
        private void btnEnd_Table1_Click(object sender, EventArgs e)
        {
            CalculateTotalPriceForTable(Tabels.Table1);
            ResetTable(Tabels.Table1,panel1);
        }

        private void btnEnd_Table2_Click(object sender, EventArgs e)
        {
            CalculateTotalPriceForTable(Tabels.Table2);
            ResetTable(Tabels.Table2, panel2);
        }

        private void btnEnd_Table3_Click(object sender, EventArgs e)
        {
          
            CalculateTotalPriceForTable(Tabels.Table3);
            ResetTable(Tabels.Table3, panel3);
      
        }

        private void btnEnd_Table4_Click(object sender, EventArgs e)
        {
            CalculateTotalPriceForTable(Tabels.Table4);
            ResetTable(Tabels.Table4, panel4);
        }

        private void btnEnd_Table5_Click(object sender, EventArgs e)
        {
            CalculateTotalPriceForTable(Tabels.Table5);
            ResetTable(Tabels.Table5, panel5);
        }

        private void btnEnd_Table6_Click(object sender, EventArgs e)
        {
            CalculateTotalPriceForTable(Tabels.Table6);
            ResetTable(Tabels.Table6, panel6);
        }

        private void btnEnd_Table7_Click(object sender, EventArgs e)
        {
            CalculateTotalPriceForTable(Tabels.Table7);
            ResetTable(Tabels.Table7, panel7);
        }

        private void btnEnd_Table8_Click(object sender, EventArgs e)
        {
            CalculateTotalPriceForTable(Tabels.Table8);
            ResetTable(Tabels.Table8, panel8);
        }

  
    }
}
