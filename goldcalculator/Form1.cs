using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace goldcalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void gldgrm_TextChanged(object sender, EventArgs e)
        {
            if (gldgrm.Text != "" && grmcst.Text != "" && cstusd.Text != "" && crrncy.Text != "" && prc.Text != "" && prft.Text != "")
            {
                double goldgram;
                double gramcost;
                double costusd;
                double currency;
                double costazn;
                double pricee;
                double profit;


                goldgram = Convert.ToDouble(gldgrm.Text);
                gramcost = Convert.ToDouble(grmcst.Text);
                costusd = Convert.ToDouble(cstusd.Text);
                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);

                costusd = goldgram * gramcost;

                cstusd.Text = costusd.ToString();

                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);

                currency = costusd * 1.70;
                cstazn.Text = costazn.ToString();

                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                profit = pricee - costazn;

                prft.Text = profit.ToString();

            }
        }

        private void grmcst_TextChanged(object sender, EventArgs e)
        {
            if (gldgrm.Text != "" && grmcst.Text != "" && cstusd.Text != "" && crrncy.Text != "" && prc.Text != "" && prft.Text != "")
            {
                double goldgram;
                double gramcost;
                double costusd;
                double currency;
                double costazn;
                double pricee;
                double profit;


                goldgram = Convert.ToDouble(gldgrm.Text);
                gramcost = Convert.ToDouble(grmcst.Text);
                costusd = Convert.ToDouble(cstusd.Text);
                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);

                costusd = goldgram * gramcost;

                cstusd.Text = costusd.ToString();

                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);

                currency = costusd * 1.70;
                cstazn.Text = costazn.ToString();

                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                profit = pricee - costazn;

                prft.Text = profit.ToString();
            }
        }

        private void cstusd_TextChanged(object sender, EventArgs e)
        {
            if (gldgrm.Text != "" && grmcst.Text != "" && cstusd.Text != "" && crrncy.Text != "" && prc.Text != "" && prft.Text != "")
            {
                double goldgram;
                double gramcost;
                double costusd;
                double currency;
                double costazn;
                double pricee;
                double profit;


                goldgram = Convert.ToDouble(gldgrm.Text);
                gramcost = Convert.ToDouble(grmcst.Text);
                costusd = Convert.ToDouble(cstusd.Text);
                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);

                costusd = goldgram * gramcost;

                cstusd.Text = costusd.ToString();

                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);

                currency = costusd * 1.70;
                cstazn.Text = costazn.ToString();

                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                profit = pricee - costazn;

                prft.Text = profit.ToString();

            }
        }

        private void crrncy_TextChanged(object sender, EventArgs e)
        {
            if (gldgrm.Text != "" && grmcst.Text != "" && cstusd.Text != "" && crrncy.Text != "" && prc.Text != "" && prft.Text != "")
            {
                double goldgram;
                double gramcost;
                double costusd;
                double currency;
                double costazn;
                double pricee;
                double profit;


                goldgram = Convert.ToDouble(gldgrm.Text);
                gramcost = Convert.ToDouble(grmcst.Text);
                costusd = Convert.ToDouble(cstusd.Text);
                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);

                costusd = goldgram * gramcost;

                cstusd.Text = costusd.ToString();

                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);

                currency = costusd * 1.70;
                cstazn.Text = costazn.ToString();

                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                profit = pricee - costazn;

                prft.Text = profit.ToString();
            }
        }

        private void cstazn_TextChanged(object sender, EventArgs e)
        {
            if (gldgrm.Text != "" && grmcst.Text != "" && cstusd.Text != "" && crrncy.Text != "" && prc.Text != "" && prft.Text != "")
            {
                double goldgram;
                double gramcost;
                double costusd;
                double currency;
                double costazn;
                double pricee;
                double profit;


                goldgram = Convert.ToDouble(gldgrm.Text);
                gramcost = Convert.ToDouble(grmcst.Text);
                costusd = Convert.ToDouble(cstusd.Text);
                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);

                costusd = goldgram * gramcost;

                cstusd.Text = costusd.ToString();

                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);

                currency = costusd * 1.70;
                cstazn.Text = costazn.ToString();

                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                profit = pricee - costazn;

                prft.Text = profit.ToString();
            }






























            }

        private void prc_TextChanged(object sender, EventArgs e)
        {

            if (gldgrm.Text != "" && grmcst.Text != "" && cstusd.Text != "" && crrncy.Text != "" && prc.Text != "" && prft.Text != "")
            {
                double goldgram;
                double gramcost;
                double costusd;
                double currency;
                double costazn;
                double pricee;
                double profit;


                goldgram = Convert.ToDouble(gldgrm.Text);
                gramcost = Convert.ToDouble(grmcst.Text);
                costusd = Convert.ToDouble(cstusd.Text);
                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);

                costusd = goldgram * gramcost;

                cstusd.Text = costusd.ToString();

                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);

                currency = costusd * 1.70;
                cstazn.Text = costazn.ToString();

                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                profit = pricee - costazn;

                prft.Text = profit.ToString();
            }




























            }

        private void prft_TextChanged(object sender, EventArgs e)
        {
            if (gldgrm.Text != "" && grmcst.Text != "" && cstusd.Text != "" && crrncy.Text != "" && prc.Text != "" && prft.Text != "")
            {
                double goldgram;
                double gramcost;
                double costusd;
                double currency;
                double costazn;
                double pricee;
                double profit;


                goldgram = Convert.ToDouble(gldgrm.Text);
                gramcost = Convert.ToDouble(grmcst.Text);
                costusd = Convert.ToDouble(cstusd.Text);
                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);

                costusd = goldgram * gramcost;

                cstusd.Text = costusd.ToString();

                currency = Convert.ToDouble(crrncy.Text);
                costazn = Convert.ToDouble(cstazn.Text);

                currency = costusd * 1.70;
                cstazn.Text = costazn.ToString();

                pricee = Convert.ToDouble(prc.Text);
                profit = Convert.ToDouble(prft.Text);
                costazn = Convert.ToDouble(cstazn.Text);
                profit = pricee - costazn;

                prft.Text = profit.ToString();
            }




























            }
        }






























            }