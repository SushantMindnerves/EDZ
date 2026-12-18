using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.IO;

namespace BAL
{
    public class GridViewExportUtil
    {
        public GridViewExportUtil()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="gv"></param>
        public static void Export(string fileName, GridView gv)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", fileName));
            //HttpContext.Current.Response.ContentType = "application/force-download";
            HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    //  Create a form to contain the grid
                    Table table = new Table();

                    for (int i = 0; i < gv.HeaderRow.Cells.Count; i++)
                    {
                        //  add the header row to the table
                        if (gv.HeaderRow != null)
                        {
                            gv.HeaderRow.Cells[i].Style.Add("background-color", "#592D00");
                            gv.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
                            gv.HeaderRow.Cells[i].Style.Add("border", "solid");
                            gv.HeaderRow.Cells[i].Style.Add("Border-Width", "thin");
                            GridViewExportUtil.PrepareControlForExport(gv.HeaderRow);
                            table.Rows.Add(gv.HeaderRow);
                        }
                    }

                    //  add each of the data rows to the table
                    foreach (GridViewRow row in gv.Rows)
                    {
                        for (int i = 0; i < row.Cells.Count; i++)
                        {
                            row.Cells[i].Style.Add("Border-Width", "thin");
                            row.Cells[i].BorderStyle = BorderStyle.Solid;
                            row.Cells[i].VerticalAlign = VerticalAlign.Top;
                        }

                        //row.Style.Add("Border-Width", "thin");
                        //row.BorderStyle = BorderStyle.Solid;

                        if ((row.FindControl("imgSO") as Image) != null)
                        {
                            if ((row.FindControl("imgSO") as Image).AlternateText != string.Empty)
                            {
                                row.Height = 185;
                                row.Cells[2].Width = 180;
                            }
                        }

                        GridViewExportUtil.PrepareControlForExport(row);
                        table.Rows.Add(row);
                    }

                    //  add the footer row to the table
                    if (gv.FooterRow != null)
                    {
                        GridViewExportUtil.PrepareControlForExport(gv.FooterRow);
                        table.Rows.Add(gv.FooterRow);
                    }

                    //  render the table into the htmlwriter
                    table.RenderControl(htw);

                    //  render the htmlwriter into the response
                    HttpContext.Current.Response.Write(sw.ToString());
                    HttpContext.Current.Response.End();
                }
            }
        }

        /// <summary>
        /// Replace any of the contained controls with literals
        /// </summary>
        /// <param name="control"></param>
        private static void PrepareControlForExport(Control control)
        {
            string imageUrl = string.Empty;
            for (int i = 0; i < control.Controls.Count; i++)
            {
                Control current = control.Controls[i];
                if (current is LinkButton)
                {
                    if (((LinkButton)current).Text.ToLower() == "click")
                    {
                        control.Controls.Remove(current);
                        control.Controls.AddAt(i, new LiteralControl(string.Empty));
                    }
                    else
                    {
                        control.Controls.Remove(current);
                        control.Controls.AddAt(i, new LiteralControl((current as LinkButton).Text));
                    }
                }
                else if (current is ImageButton)
                {
                    control.Controls.Remove(current);
                    control.Controls.AddAt(i, new LiteralControl((current as ImageButton).AlternateText));
                }
                else if (current is HyperLink)
                {
                    control.Controls.Remove(current);
                    control.Controls.AddAt(i, new LiteralControl((current as HyperLink).Text));
                }
                else if (current is DropDownList)
                {
                    control.Controls.Remove(current);
                    control.Controls.AddAt(i, new LiteralControl((current as DropDownList).SelectedItem.Text));
                }
                else if (current is CheckBox)
                {
                    control.Controls.Remove(current);
                    control.Controls.AddAt(i, new LiteralControl((current as CheckBox).Checked ? "True" : "False"));
                }
                else if (current is Image)
                {
                    control.Controls.Remove(current);
                    if ((current as Image).AlternateText != string.Empty)
                    {
                        HtmlGenericControl html = new HtmlGenericControl();
                        html.InnerHtml = "<img src='" + (current as Image).AlternateText + "' width='176' height='178' border='1'>";
                        control.Controls.AddAt(i, html);
                    }
                }

                if (current.HasControls())
                {
                    GridViewExportUtil.PrepareControlForExport(current);
                }
            }
        }
    }
}
