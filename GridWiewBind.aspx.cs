using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class GridWiewBind : System.Web.UI.Page
{
    private DataSet GetData()
    {
        BankingService bankingService = new BankingService();
        return bankingService.GetUsers();
    }
    private void PopulateGrid()
    {
        GridView1.DataSource = GetData();
        GridView1.DataBind();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
}