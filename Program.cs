using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flower_s_shop
{
    internal class Program
    {
        private static void ShowPrices()

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "Select * from prices;";
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                Console.WriteLine("Price\tMakat");
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0}\t{1}", mySqlDataReader["price"].ToString(), mySqlDataReader["mkt"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void Insert(string s)
        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = s;
                mySqlConnection.Open();
                int n = mySqlCommand.ExecuteNonQuery();
                Console.WriteLine("Added : " + n);
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void Delete(string s)
        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = s;
                mySqlConnection.Open();
                int n = mySqlCommand.ExecuteNonQuery();
                Console.WriteLine("Deleted : " + n);
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void ShortDelivery()

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "select Nurseries.* from Nurseries where Nurseries.Delivery_Days=(select min(Delivery_Days) from Nurseries);"; 
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                //Console.WriteLine("Short delivery days");
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0} with {1} Delivery Days", mySqlDataReader["nursery2"].ToString(), mySqlDataReader["Delivery_Days"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void HighRecommand()

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "select Nurseries.* from Nurseries where Nurseries.rating=(select max(rating) from Nurseries);"; // command SQL
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                Console.WriteLine("High recommanded nursery:");
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0} with {1} stars!!!", mySqlDataReader["nursery2"].ToString(), mySqlDataReader["rating"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void CheapestPla()

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "select Plant,Nursery from Plants inner join Prices on Plants.Makat=prices.mkt where price=(select min(price) from prices);"; // command SQL
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                Console.WriteLine("Chepest Plant\tNursery");
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0}\t{1}", mySqlDataReader["Plant"].ToString(), mySqlDataReader["Nursery"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void CompareByPlant(string P)

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "select Plants.Plant,PRICES.price,Nurseries.* from Plants,prices,Nurseries where PRICES.mkt=Plants.Makat and plant='" + P + "' and PLANTS.Nursery=Nurseries.Nursery2;";
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                Console.WriteLine("Plant           Price   Nursery         City                Phone               Adress          Delivery     Rating");
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0}\t{1}\t{2,-10}\t{3,-20}{4,-20}{5,-20}{6,-10}{7}", mySqlDataReader["Plant"].ToString(), mySqlDataReader["Price"].ToString(), mySqlDataReader["Nursery2"].ToString(), mySqlDataReader["City"].ToString(), mySqlDataReader["Phone"].ToString(), mySqlDataReader["Adress"].ToString(), mySqlDataReader["Delivery_Days"].ToString(), mySqlDataReader["Rating"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void ShowByNursery(string NY)

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "Select Plants.* from Plants where Nursery='" + NY + "';"; 
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                Console.WriteLine("Plant     Nursery   Color          Size      Makat");
                Console.WriteLine();
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0,-10}{1,-10}{2,-15}{3,-10}{4}", mySqlDataReader["Plant"].ToString(), mySqlDataReader["Nursery"].ToString(), mySqlDataReader["Color"].ToString(), mySqlDataReader["Size"].ToString(), mySqlDataReader["Makat"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void ShowAllPlants()

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "Select * from PLANTS order by Plant;"; 
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                Console.WriteLine("Plant\t   Nursery    Color           Size        Makat");
                Console.WriteLine();
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0,-10} {1,-10} {2,-15} {3,-5}         {4,-5}", mySqlDataReader["Plant"].ToString(), mySqlDataReader["Nursery"].ToString(), mySqlDataReader["Color"].ToString(), mySqlDataReader["Size"].ToString(), mySqlDataReader["Makat"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void ShowAllNurseries()

        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = "Select * from Nurseries order by nursery2;";
                mySqlConnection.Open();
                SqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
                Console.WriteLine("Nursery         City            Phone           Adress          Delivery_Days       Rating");
                Console.WriteLine();
                while (mySqlDataReader.Read())
                {

                    Console.WriteLine("{0,-15}\t{1,-15}\t{2,-10}\t{3,-10}\t{4,-20}{5,-20}", mySqlDataReader["Nursery2"].ToString(), mySqlDataReader["City"].ToString(), mySqlDataReader["Phone"].ToString(), mySqlDataReader["Adress"].ToString(), mySqlDataReader["Delivery_Days"].ToString(), mySqlDataReader["Rating"].ToString());
                }

                mySqlDataReader.Close();
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        private static void FuncNotSelect(string strSQL)
        {
            try
            {
                SqlConnection mySqlConnection = new SqlConnection("server=LAPTOP-OC6H5JFK;database=Compare;Integrated Security=SSPI;");
                SqlCommand mySqlCommand = mySqlConnection.CreateCommand();
                mySqlCommand.CommandText = strSQL; 
                mySqlConnection.Open();
                int n = mySqlCommand.ExecuteNonQuery();
                Console.WriteLine("affected rows : " + n);
                mySqlConnection.Close();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
        }
        static void Main(string[] args)
        {
            FuncNotSelect("create table PLANTS (Plant nvarchar(10) not null,Nursery nvarchar(30) not null ,color nvarchar(15),Size nvarchar(5),Makat int not null primary key)");
            FuncNotSelect("insert into PLANTS values ('Aloevera','Heaven','Green','medum',11)," +
            "('Aloevera','Diamond','Green','large',87)," +
            "('Aloevera','Greeny','Green','small',379)," +
            "('aloevera','Loveplant','Green','small',422)," +
            "('Bamboo','Heaven','Brown','medum',301)," +
            "('Bamboo','Diamond','Brown','large',99)," +
            "('Bamboo','Greeny','Brown','large',34)," +
            "('Bamboo','Loveplant','Brown','large',100)," +
            "('Photus','Heaven','Dark Green','small',725)," +
            "('Photus','Diamond','Dark Green','medum',80)," +
            "('Photus','Greeny','Dark Green','medum',27)," +
            "('Photus','Loveplant','Dark Green','large',26)," +
            "('Sunflower','Heaven','Yellow','small',35)," +
            "('Sunflower','Diamond','Yellow','small',42)," +
            "('Sunflower','Greeny','Yellow','medum',97)," +
            "('Sunflower','Loveplant','Yellow','large',12)," +
            "('Rose','Diamond','Red','large',444)," +
            "('Rose','Loveplant','Red','small',664)," +
            "('Lemon','Heaven','Yellow','small',889)," +
            "('Lemon','Greeny','Yellow','medum',778)," +
            "('Mango','Diamond','Orange','medum',826)," +
            "('mango','Greeny','Orange','large',765)");
            FuncNotSelect("create table NURSERIES (Nursery2 nvarchar (30) not null primary key,City nvarchar(30),Phone nvarchar(10),Adress nvarchar(50),Delivery_Days int,Rating int)");
            FuncNotSelect("insert into NURSERIES values('Haven','Beer Sheva','08-1234567','Bazel 9',5,5)," +
                "('Diamond','Haifa','04-7655321','Herzel 25',14,3)," +
                "('Greeny','Netanya','09-1231235','Rokah 70',10,4)," +
                "('Loveplant','Jerusalem','02-1112536','Yafo 194',7,2)");
            FuncNotSelect("create table PRICES (Price float,Mkt int not null primary key)");
            FuncNotSelect("insert into PRICES values (30,11),(45,87),(40,379),(35,422),(50,301),(70,99),(80,34),(75,100),(120,725),(130,80),(140,27),(105,26),(60,35),(70,42),(52,97),(48,12),(80,444),(75,664),(200,889),(350,778),(700,826),(900,765)");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1.  Show All Plants ");
                Console.WriteLine("2.  Show All Nurseries ");
                Console.WriteLine("3.  Show Plants By Nursery ");
                Console.WriteLine("4.  Compare Price By Choosing Plant ");
                Console.WriteLine("5.  Show The Cheapest Plant");
                Console.WriteLine("6.  High Recommanded Nursery ");
                Console.WriteLine("7.  Delete Low Recommanded Nursery ");
                Console.WriteLine("8.  Add New Nursery ");
                Console.WriteLine("9.  Shorter Delivery Days ");
                Console.WriteLine("10. Update Plant Price ");
                Console.WriteLine("11. Prices ");
                Console.WriteLine("12. Exit ");
                Console.WriteLine("enter number : ");

                int num = int.Parse(Console.ReadLine());
                if (num == 1)
                {
                    ShowAllPlants();
                    Console.ReadKey();

                }

                if (num == 2)
                {
                    ShowAllNurseries();
                    Console.ReadKey();
                }

                if (num == 3)
                {
                    Console.WriteLine("enter nurserey:");
                    string s=Console.ReadLine();
                    ShowByNursery(s);
                    Console.ReadLine();
                }

                if (num == 4)
                {
                    Console.WriteLine("enter plant:");
                    string p=Console.ReadLine();
                    CompareByPlant(p);
                    Console.ReadLine();
                }

                if (num == 5)
                {
                    CheapestPla();
                    Console.ReadLine();
                }

                if (num == 6)
                {
                    HighRecommand();
                    Console.ReadLine();
                }

                if (num == 7)
                {
                    Console.WriteLine("Enter Nursery :");
                    string n=Console.ReadLine();
                    Delete("delete from Nurseries where Nursery2='"+n+"'");
                    Console.ReadLine();
                }

                if (num == 8)
                {
                    Console.WriteLine("Enter Nursery :");
                    string m=Console.ReadLine();
                    Console.WriteLine("Enter City :");
                    string c=Console.ReadLine();
                    Console.WriteLine("Enter Phone :");
                    string P=Console.ReadLine();
                    Console.WriteLine("Enter Adress :");
                    string a=Console.ReadLine();
                    Console.WriteLine("Enter Delivery :");
                    int d=int.Parse(Console.ReadLine());
                    Console.WriteLine("Rating :");
                    int r=int.Parse(Console.ReadLine());
                    Insert("insert into Nurseries values ('"+m+"','"+c+"','"+P+"','"+a+"',"+d+","+r+")");
                    Console.ReadLine();
                }

                if (num == 9)
                {
                    ShortDelivery();
                    Console.ReadLine();
                }

                if (num == 10)
                {
                    Console.WriteLine("Enter Makat :");
                    int mkt=int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter price :");
                    float f=float.Parse(Console.ReadLine());
                    FuncNotSelect("update prices set price="+f+" where mkt="+mkt+";");
                    Console.ReadLine();
                }

                if (num == 11)
                {
                    ShowPrices();
                    Console.ReadKey();
                }

                if (num == 12)
                {
                    break;
                }
            }
            Console.WriteLine("Thank You!");
            Console.ReadKey();
        }
    }
}
