using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;

namespace u24979962_Prac9.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection myConnection = new SqlConnection(Globals.ConnectionString);
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Insert()
        {
            return View();
        }

        public ActionResult DoInsert(string name, string club, int age, string fee)
        {
            try
            {
                //SqlCommand insertCommand = new SqlCommand("insert into Name values('" + name + "')", myConnection);
                string insert = "Insert into Name (Name, Club_Name, Age, Fee) Values (@Name, @Club, @Age, @Fee)";
                SqlCommand insertCommand = new SqlCommand(insert, myConnection);
                insertCommand.Parameters.AddWithValue("@Name",name);
               insertCommand.Parameters.AddWithValue("@Club", club);
                insertCommand.Parameters.AddWithValue("@Age", age);
                insertCommand.Parameters.AddWithValue("@Fee", fee);

                myConnection.Open();
                ViewBag.Message = "Success: " + insertCommand.ExecuteNonQuery() + " rows added";
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult Update()
        {
            return View();
        }
        public ActionResult DoUpdate(int id, string name)
        {
            try
            {
                SqlCommand updateCommand = new SqlCommand("Update Name Set Name = '" + name + "' where ID =" + id, myConnection);
                myConnection.Open();
                ViewBag.Message = "Success: " + updateCommand.ExecuteNonQuery() + " rows updated";
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult Delete()
        {
            return View();
        }

        public ActionResult DoDelete(int id)
        {
            try
            {
                SqlCommand deleteCommand = new SqlCommand("Delete from Name where ID=" + id, myConnection);
                myConnection.Open();
                ViewBag.Message = "Success: " + deleteCommand.ExecuteNonQuery() + " rows deleted";
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}