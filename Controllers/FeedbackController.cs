using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebApplication2.Models;
using WebApplication2.Models.Repositories;
namespace WebApplication2.Controllers
{
    public class FeedbackController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GiveFeedback()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GiveFeedback(Feedback feedback)
        {
            FeedbackRepository obj = new FeedbackRepository();
            obj.SaveFeedback(feedback);
            return RedirectToAction("feedbackSummary", feedback);
        }
        [HttpGet]
        public IActionResult FeedbackSummary(Feedback feedback)
        {
            return View(feedback);
        }
        [HttpGet]
        public IActionResult AllFeedbacks()
        {
            string conn = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Feedback;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
            List<Feedback> feedbackList = new List<Feedback>();
            SqlConnection connection = new SqlConnection(conn);
            connection.Open();
            string query = "SELECT * FROM FEEDBACKS";
            SqlCommand cmd = new SqlCommand(query, connection);
            SqlDataReader reader = cmd.ExecuteReader();
            while(reader.Read())
            {
                Feedback f = new Feedback();
                f.Id = (int)reader["Id"];
                f.StudentName = (string)reader["StudentName"];
                f.Course = (string)reader["Course"];
                f.Comments = (string)reader["Comments"];
                f.Ratings = (int)reader["Ratings"];
                feedbackList.Add(f);

            }
            connection.Close();
            return View(feedbackList);
        }
    }
}
