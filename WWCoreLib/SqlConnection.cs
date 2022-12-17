using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WWCoreLib
{
    /// <summary>
    /// Provides tools for SQL-queries processing within the connection to database.
    /// Supports persistent and re-opening connection modes.
    /// </summary>
    public class SqlConnector
    {
        private readonly string connectionString;
        private readonly bool persistConnection;
        private SqlConnection conn;

        /// <summary>
        /// Standart constructor.
        /// </summary>
        /// <param name="connStr">Connection string describing parameters of database connection.</param>
        public SqlConnector(string connStr, bool _persistConnection = false)
        {
            connectionString = connStr;
            persistConnection = _persistConnection;
        }

        /// <summary>
        /// Performs number of SQL-queries to database according to connection string. 
        /// </summary>
        /// <param name="requestStr">String containing SQL queries to database that should be processed.</param>
        /// <returns>List of databases, containng results of SELECT or FETCH requests.</returns>
        public List<DataTable> Request(string requestStr)
        {
            try
            {
                if (persistConnection)
                    KeepAlive();
                return DoRequest(requestStr);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }       

        /// <summary>
        /// Using mode with persistent connection to SQL database server, makes sure that connection is alive before using it. Creates new connection and disposes dead one, if nessesary.
        /// </summary>
        private void KeepAlive()
        {
            if(conn != null)
            {
                // reopen connection if it is closed
                if (conn.State == ConnectionState.Closed) 
                {
                    conn.Dispose();
                    conn = new SqlConnection(connectionString);
                    conn.Open();
                }     

                // close and reopen connection if it is broken
                else if (conn.State == ConnectionState.Broken)
                {
                    conn.Close();
                    conn.Dispose();
                    conn = new SqlConnection(connectionString);
                    conn.Open();
                }                    
            }
            else
            {
                // create and open connection if it doesn't exist
                conn = new SqlConnection(connectionString);
                conn.Open();
            }               
        }

        /// <summary>
        /// Process number SQL-queries passed by request string.
        /// </summary>
        /// <param name="requestStr">String that contains SQL-queries strings divided by semicolons.</param>
        /// <returns>List of DataTable objects representing result of select and fetch queries.</returns>
        private List<DataTable> DoRequest(string requestStr)
        {
            List<DataTable> tables = new List<DataTable>();

            // divide string by semicolon into separate queries
            string[] queries = ParseRequest(requestStr);

            // execute every query
            foreach (string query in queries)
                if (query.ToLower()[0] != 's' && query.ToLower()[0] != 'f')
                {
                    // write query processing
                    using (conn = new SqlConnection(connectionString))
                    {
                        SqlCommand command = new SqlCommand(query, conn);
                        command.Connection.Open();
                        command.ExecuteNonQuery();
                    }                   
                }                 
                else   
                    //read query processing
                    tables.Add(ExtractTable(query));
            return tables;
        }

        /// <summary>
        /// Divides request string into separate queries.
        /// </summary>
        /// <param name="request">Source string to divide.</param>
        /// <returns>Array of strings representing SQL queries.</returns>
        private string[] ParseRequest(string request)
        {
            request = request.Replace("\r\n", " ").Replace("\t", " ");
            string[] queries = request.Split(new char[] { ';' },StringSplitOptions.RemoveEmptyEntries);
            foreach (string str in queries) str.Trim();            

            return queries;
        }

        /// <summary>
        /// Read information received from SELECT or FETCH query into DataTable.
        /// </summary>
        /// <param name="query">String representing SQL query.</param>        
        /// <returns>DataTable which is the answer of database to proccessed query.</returns>
        private DataTable ExtractTable(string query)
        {
            if(persistConnection)
            {
                // perform command with standart methods for persistent connection
                SqlCommand command = new SqlCommand(query, conn);
                DataSet ds = new DataSet();
                using (SqlDataAdapter da = new SqlDataAdapter(command))
                {
                    da.Fill(ds);
                }
                if (ds.Tables.Count == 0) return null;
                ds.Tables[0].TableName = query;
                return ds.Tables[0];
            }
            else
            {
                // perform command in a manual way for re-opened connection
                DataTable dt = new DataTable(query);                
                using (conn = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, conn);
                    command.Connection.Open();

                    SqlDataReader reader = command.ExecuteReader();
                    try
                    {
                        // add columns to a a table according to schema
                        DataTable scheme = reader.GetSchemaTable();
                        foreach (DataRow row in scheme.Rows)
                            dt.Columns.Add((string)row["ColumnName"], (Type)row["DataType"]);

                        // read field values into datatable
                        object[] val = new object[scheme.Rows.Count];
                        dt.BeginLoadData();
                        while (reader.Read())
                        {
                            reader.GetValues(val);
                            dt.LoadDataRow(val, true);
                        }
                        dt.EndLoadData();
                    }
                    finally
                    {
                        reader.Close();
                    }
                }
                return dt;
            }
        }                
    }
}
