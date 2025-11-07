using Microsoft.Data.SqlClient;
using System;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApplication2.Models.Repositories
{
    public class FeedbackRepository
    {
        public void SaveFeedback(Feedback feedback)
        {
            string conn = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Feedback;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
            SqlConnection connection = new SqlConnection(conn);
            connection.Open();
            string query = "INSERT INTO Feedbacks ( StudentName, Course, Comments, Ratings,DateSubmitted) VALUES ( @StudentName, @Course, @Comments, @Ratings, @DateSubmitted)";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@StudentName", feedback.StudentName);
            cmd.Parameters.AddWithValue("@Course", feedback.Course);
            cmd.Parameters.AddWithValue("@Comments", feedback.Comments);
            cmd.Parameters.AddWithValue("@Ratings", feedback.Ratings);
            cmd.Parameters.AddWithValue("@DateSubmitted", DateTime.Now);
            cmd.ExecuteNonQuery();
            connection.Close();

         }
    }
}
