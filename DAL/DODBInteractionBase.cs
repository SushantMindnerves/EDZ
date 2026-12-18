
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Configuration;
using System.Data.SqlClient;

namespace DAL
{
   
    // /// <summary>
    // /// Purpose: General interface of the API generated. Contains only common methods of all classes.
    // /// </summary>
    public interface ICommonDBAccess
    {
        bool Insert();
        bool Update();
        bool Delete();
        DataTable SelectOne();
        DataTable SelectAll();
        //Function selectonerolecode() As DataTable
    }


    // /// <summary>
    // /// Purpose: Abstract base class for Database Interaction classes.
    // /// </summary>
    public abstract class DODBInteractionBase : IDisposable, ICommonDBAccess
    {

        #region " Class Member Declarations "

        protected SqlConnection sqMainConnection;
        public int iRowsAffected;
        public int i32ErrorCode;

        protected bool blnMainConnectionIsCreatedLocal;
        protected DOConnectionProvider CPMainConnectionProvider;
        private bool _isDisposed;
        #endregion


        // /// <summary>
        // /// Purpose: Class constructor.
        // /// </summary>
        public DODBInteractionBase()
        {
            // // Initialize the class' members.
            InitClass();
        }


        // /// <summary>
        // /// Purpose: Initializes class members.
        // /// </summary>
        private void InitClass()
        {
            // // create all the objects and initialize other members.
            sqMainConnection = new SqlConnection();
            blnMainConnectionIsCreatedLocal = true;
            CPMainConnectionProvider = null;
            //AppSettingsReader _configReader = new AppSettingsReader();

            // // Set connection string of the sqlconnection object
            //sqMainConnection.ConnectionString = _configReader.GetValue("SqlConnString", "".GetType()).ToString();
            sqMainConnection.ConnectionString = ConfigurationManager.ConnectionStrings["SqlConnStringHR_WorkFlows"].ConnectionString;
            _isDisposed = false;
        }


        // /// <summary>
        // /// Purpose: Implements the IDispose' method Dispose.
        // /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }


        // /// <summary>
        // /// Purpose: Implements the Dispose functionality.
        // /// </summary>
        protected virtual void Dispose(bool isDisposing)
        {
            // // Check to see if Dispose has already been called.
            if (!_isDisposed)
            {
                if (isDisposing)
                {
                    // // Dispose managed resources.
                    if (blnMainConnectionIsCreatedLocal)
                    {
                        // // Object is created in this class, so destroy it here.
                        sqMainConnection.Close();
                        sqMainConnection.Dispose();
                        blnMainConnectionIsCreatedLocal = true;
                    }
                    CPMainConnectionProvider = null;
                    sqMainConnection = null;
                }
            }
            _isDisposed = true;
        }


        // /// <summary>
        // /// Purpose: Implements the ICommonDBAccess.Insert() method.
        // /// </summary>

        public virtual bool Insert()
        {
            // // No implementation, throw exception
            throw new NotImplementedException();
        }


        // /// <summary>
        // /// Purpose: Implements the ICommonDBAccess.Delete() method.
        // /// </summary>
        public virtual bool Delete()
        {
            // // No implementation, throw exception
            throw new NotImplementedException();
        }


        // /// <summary>
        // /// Purpose: Implements the ICommonDBAccess.Update() method.
        // /// </summary>
        public virtual bool Update()
        {
            // // No implementation, throw exception
            throw new NotImplementedException();
        }


        // /// <summary>
        // /// Purpose: Implements the ICommonDBAccess.SelectOne() method.
        // /// </summary>
        public virtual DataTable SelectOne()
        {
            // // No implementation, throw exception
            throw new NotImplementedException();
        }


        // /// <summary>
        // /// Purpose: Implements the ICommonDBAccess.SelectAll() method.
        // /// </summary>
        public virtual DataTable SelectAll()
        {
            // // No implementation, throw exception
            throw new NotImplementedException();
        }


        #region " Class Property Declarations "

        public DOConnectionProvider MainConnectionProvider
        {
            set
            {
                if (value == null)
                {
                    // // Invalid value
                    throw new ArgumentNullException("MainConnectionProvider", "Nothing passed as value to this property which is not allowed.");
                }

                // // A connection provider object is passed to this class.
                // // Retrieve the SqlConnection object, if present and create a
                // // reference to it. If there is already a MainConnection object
                // // referenced by the membervar, destroy that one or simply 
                // // remove the reference, based on the flag.
                if ((sqMainConnection != null))
                {
                    // // First get rid of current connection object. Caller is responsible
                    if (blnMainConnectionIsCreatedLocal)
                    {
                        // // Is local created object, close it and dispose it.
                        sqMainConnection.Close();
                        sqMainConnection.Dispose();
                    }
                    // // Remove reference.
                    sqMainConnection = null;
                }
                CPMainConnectionProvider = (DOConnectionProvider)value;
                sqMainConnection = CPMainConnectionProvider.DBConnection;
                blnMainConnectionIsCreatedLocal = false;
            }
        }

        public int ErrorCode
        {
            get { return i32ErrorCode; }
        }

        public int RowsAffected
        {
            get { return iRowsAffected; }
        }

        #endregion

    }
}
