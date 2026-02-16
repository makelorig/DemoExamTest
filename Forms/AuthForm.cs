using ExamDemo1302.Models;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ExamDemo1302.Forms
{
    public partial class AuthForm : Form
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PHP\zad\NewDemoEx\ExamDemo1302\BD.mdf;Integrated Security=True";

        public AuthForm()
        {
            InitializeComponent();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            string sqlExpression = "SELECT * FROM Users";
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand(sqlExpression, connection);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows) 
                {
                    reader.Read();
                    if (loginBox.Text == reader.GetString(1))
                    {
                        if (passBox.Text == reader.GetString(2))
                        {
                            MainForm mainForm = new MainForm();
                            mainForm.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Пароль неверн");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Данные для входа неверны");
                    }
                }
                else
                {
                    MessageBox.Show("Пользователи не созданы");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void guestBtn_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
        }
    }
}
