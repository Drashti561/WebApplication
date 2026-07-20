using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label1.Text = "Selected date is : " + Calendar1.SelectedDate.ToString("dd-MM-yyyy")+"     Day is : " + Calendar1.SelectedDate.DayOfWeek.ToString();
        }

        protected void Submit_btn_Click(object sender, EventArgs e)
        {
            if (Male_btn.Checked)
            {
                Label1.Text = "Gender is Male";
            }
            else if (Female_btn.Checked)
            {
                Label1.Text = "Gender is Female";
            }
            else
            {
                Label1.Text = "Please Select Gender";
            }
        }

        protected void CHECK_BTN_Click(object sender, EventArgs e)
        {
            int total = 0;

            if(C.Checked) 
            {
                total += 1000;
                //total = total + 1000;
            }

            if(C_SHARP.Checked)
            {
                total += 2000;
            }

            if (JAVA.Checked)
            {
                total += 3000;
            }

            Label1.Text = "Total Price of Course : " + total;

            string name="";
            if (C.Checked)
            {
                name = "C , ";
                //total = total + 1000;
            }

            if (C_SHARP.Checked)
            {
                name += "C# , ";
            }

            if (JAVA.Checked)
            {
                name += "Java";
            }

            Label1.Text = "You Selected : " +name;

        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Label2.Text = "Your City : " + ListBox1.SelectedItem.ToString();
            Label2.Text = "Your City : " + ListBox1.SelectedItem;

        }
    }
}