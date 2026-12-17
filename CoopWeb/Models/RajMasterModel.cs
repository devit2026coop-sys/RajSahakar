using CoopDAL; 
using Cooperative.DBConnector;
using Cooperative.Models;
using Newtonsoft.Json;
 
using System;
using System.Collections.Generic;
 
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace AgriIfarms.Models
{
    public class RajMasterModel
    {
        private ILogger objILogger;
        private DBFactoryMSSQL objDBAccess;
        private DataTable dt;
        public RajMasterModel(ILogger objErrorLogger)
        {
            objILogger = objErrorLogger;
            objDBAccess = new DBFactoryMSSQL();
            dt = new DataTable();
        }
        public string GetRajMasterModificationDate(int MasterDataID)
        {
            string MODIFICATION_DATE = "";
            try
            {
                SqlCommand cmd = objDBAccess.CreateCommand("Rajmaster_GetMax_ModificationDate", DBFactoryCommandType.PROCEDURE_COMMAND);
                objDBAccess.AddParameterToCommand("@MasterDataID", DBFactoryParameterType.Int, MasterDataID);
                dt = objDBAccess.GetTable();
                if (dt.Rows.Count > 0 && dt.Rows[0]["MODIFICATION_DATE"].ToString() != "")
                {
                    MODIFICATION_DATE = dt.Rows[0]["MODIFICATION_DATE"].ToString();
                }
            }
            catch (Exception ex)
            {
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AgriIfarms.Models.RajMasterModel", FunctionName = "GetRajMasterModificationDate()" }, ex);
            }
            return MODIFICATION_DATE;
        }
        public string SaveRajMasterData(int MasterDataID, string EmpResponse,string IsModifyDate)
        {
            long result = 0;
            DBFactoryMSSQL conn = new DBFactoryMSSQL();
            SqlConnection sqlConnection = conn.GetConnection;
            SqlTransaction transaction;
            sqlConnection.Open();
            transaction = sqlConnection.BeginTransaction();

            try
            {
                if (IsModifyDate != null && IsModifyDate != "")
                {
                    IsModifyDate = "0";
                }
                else
                {
                    IsModifyDate = "1";
                }


                IsModifyDate = "1";
                if (MasterDataID == 1)
                {
                    BankData BankData = JsonConvert.DeserializeObject<BankData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach(BankRajMasterData ObjBank in BankData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_BankData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@BANK_ID", DBFactoryParameterType.NVarchar, ObjBank.BANK_ID);
                        objDBAccess.AddParameterToCommand("@BANK_NAME", DBFactoryParameterType.NVarchar, ObjBank.BANK_NAME);
                        objDBAccess.AddParameterToCommand("@BANKNAME_MANGAL", DBFactoryParameterType.NVarchar, ObjBank.BANKNAME_MANGAL);
                        objDBAccess.AddParameterToCommand("@BANK_TYPE", DBFactoryParameterType.NVarchar, ObjBank.BANK_TYPE);
                        objDBAccess.AddParameterToCommand("@ABBREVIATION", DBFactoryParameterType.NVarchar, ObjBank.ABBREVIATION);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjBank.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@IS_ACTIVE", DBFactoryParameterType.NVarchar, ObjBank.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjBank.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjBank.REMARKS);
                        objDBAccess.AddParameterToCommand("@MAXLENGTH", DBFactoryParameterType.NVarchar, ObjBank.MAXLENGTH);
                        objDBAccess.AddParameterToCommand("@MINLENGTH", DBFactoryParameterType.NVarchar, ObjBank.MINLENGTH);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjBank.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjBank.VERSION);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }
                }
                if (MasterDataID == 2)
                {
                    BankBranchData BankBranchData = JsonConvert.DeserializeObject<BankBranchData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (BankBranchRajMasterData ObjBankBranch in BankBranchData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_BankBranchData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@BANK_BRANCH_ID", DBFactoryParameterType.NVarchar, ObjBankBranch.BANK_BRANCH_ID);
                        objDBAccess.AddParameterToCommand("@BRANCH_ADDRESS", DBFactoryParameterType.NVarchar, ObjBankBranch.BRANCH_ADDRESS);
                        objDBAccess.AddParameterToCommand("@IFSC_CODE", DBFactoryParameterType.NVarchar, ObjBankBranch.IFSC_CODE);
                        objDBAccess.AddParameterToCommand("@MICR", DBFactoryParameterType.NVarchar, ObjBankBranch.MICR);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjBankBranch.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjBankBranch.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjBankBranch.VERSION);
                        objDBAccess.AddParameterToCommand("@IS_ACTIVE", DBFactoryParameterType.NVarchar, ObjBankBranch.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjBankBranch.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@BANK_ID", DBFactoryParameterType.NVarchar, ObjBankBranch.BANK_ID);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ID", DBFactoryParameterType.NVarchar, ObjBankBranch.DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjBankBranch.REMARKS);
                        objDBAccess.AddParameterToCommand("@STATE_ID", DBFactoryParameterType.NVarchar, ObjBankBranch.STATE_ID);
                        objDBAccess.AddParameterToCommand("@BRANCH", DBFactoryParameterType.NVarchar, ObjBankBranch.BRANCH);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }
                }
                else if (MasterDataID == 3)
                {
                    CityData CityData = JsonConvert.DeserializeObject<CityData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (CityRajMasterData ObjCity in CityData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_CityData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@CITY_ID", DBFactoryParameterType.Int, ObjCity.CITY_ID);
                        objDBAccess.AddParameterToCommand("@CITY_CODE", DBFactoryParameterType.NVarchar, ObjCity.CITY_CODE);
                        objDBAccess.AddParameterToCommand("@CITY_ENG", DBFactoryParameterType.NVarchar, ObjCity.CITY_ENG);
                        objDBAccess.AddParameterToCommand("@CITY_MANGAL", DBFactoryParameterType.NVarchar, ObjCity.CITY_MANGAL);
                        objDBAccess.AddParameterToCommand("@CITY_TYPE", DBFactoryParameterType.NVarchar, ObjCity.CITY_TYPE);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjCity.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjCity.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjCity.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjCity.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjCity.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ID", DBFactoryParameterType.Int, ObjCity.DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjCity.REMARKS);
                        objDBAccess.AddParameterToCommand("@CITY_CATEGORY_ID", DBFactoryParameterType.Int, ObjCity.CITY_CATEGORY_ID);
                        objDBAccess.AddParameterToCommand("@OLD_DISTRICT_ID", DBFactoryParameterType.Int, ObjCity.OLD_DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }
                    
                }

                else if (MasterDataID == 17)
                {
                    StateData StateData = JsonConvert.DeserializeObject<StateData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (StateRajMasterData ObjState in StateData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_StateData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@STATE_ID", DBFactoryParameterType.Int, ObjState.STATE_ID);
                        objDBAccess.AddParameterToCommand("@STATE_CODE", DBFactoryParameterType.NVarchar, ObjState.STATE_CODE);
                        objDBAccess.AddParameterToCommand("@STATE_ENG", DBFactoryParameterType.NVarchar, ObjState.STATE_ENG);
                        objDBAccess.AddParameterToCommand("@STATE_MANGAL", DBFactoryParameterType.NVarchar, ObjState.STATE_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjState.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjState.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjState.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjState.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjState.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@CAPITAL", DBFactoryParameterType.NVarchar, ObjState.CAPITAL);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjState.REMARKS);
                        objDBAccess.AddParameterToCommand("@IS_STATE_UT", DBFactoryParameterType.NVarchar, ObjState.IS_STATE_UT);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 55)
                {
                    BlockData BlockData = JsonConvert.DeserializeObject<BlockData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (BlockRajMasterData ObjBlock in BlockData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_BlockData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@BLOCK_ID", DBFactoryParameterType.Int, ObjBlock.BLOCK_ID);
                        objDBAccess.AddParameterToCommand("@BLOCK_CODE", DBFactoryParameterType.NVarchar, ObjBlock.BLOCK_CODE);
                        objDBAccess.AddParameterToCommand("@BLOCK_ENG", DBFactoryParameterType.NVarchar, ObjBlock.BLOCK_ENG);
                        objDBAccess.AddParameterToCommand("@BLOCK_MANGAL", DBFactoryParameterType.NVarchar, ObjBlock.BLOCK_MANGAL);
                        objDBAccess.AddParameterToCommand("@BLOCK_STATUS", DBFactoryParameterType.NVarchar, ObjBlock.BLOCK_STATUS);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjBlock.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjBlock.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjBlock.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjBlock.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjBlock.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ID", DBFactoryParameterType.Int, ObjBlock.DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjBlock.REMARKS);
                        objDBAccess.AddParameterToCommand("@IS_TSP", DBFactoryParameterType.NVarchar, ObjBlock.IS_TSP);
                        objDBAccess.AddParameterToCommand("@BLOCK_LGCODE", DBFactoryParameterType.NVarchar, ObjBlock.BLOCK_LGCODE);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }
                    if (result > 0)
                    {
                        transaction.Commit();
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                else if (MasterDataID == 57)
                {
                    DivisionData DivisionData = JsonConvert.DeserializeObject<DivisionData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (DivisionRajMasterData ObjDivision in DivisionData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_DivisionData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@DIVISION_ID", DBFactoryParameterType.Int, ObjDivision.DIVISION_ID);
                        objDBAccess.AddParameterToCommand("@DIVISION_CODE", DBFactoryParameterType.NVarchar, ObjDivision.DIVISION_CODE);
                        objDBAccess.AddParameterToCommand("@DIVISION_ENG", DBFactoryParameterType.NVarchar, ObjDivision.DIVISION_ENG);
                        objDBAccess.AddParameterToCommand("@DIVISION_MANGAL", DBFactoryParameterType.NVarchar, ObjDivision.DIVISION_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjDivision.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjDivision.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjDivision.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjDivision.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjDivision.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjDivision.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }
                }
                else if (MasterDataID == 58)
                {
                    GPData GPData = JsonConvert.DeserializeObject<GPData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (GPRajMasterData ObjGP in GPData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_GPData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@GP_ID", DBFactoryParameterType.Int, ObjGP.GP_ID);
                        objDBAccess.AddParameterToCommand("@GP_CODE", DBFactoryParameterType.NVarchar, ObjGP.GP_CODE);
                        objDBAccess.AddParameterToCommand("@GP_ENG", DBFactoryParameterType.NVarchar, ObjGP.GP_ENG);
                        objDBAccess.AddParameterToCommand("@GP_MANGAL", DBFactoryParameterType.NVarchar, ObjGP.GP_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjGP.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjGP.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjGP.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.NVarchar, ObjGP.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjGP.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@BLOCK_ID", DBFactoryParameterType.Int, ObjGP.BLOCK_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjGP.REMARKS);
                        objDBAccess.AddParameterToCommand("@IS_TSP", DBFactoryParameterType.NVarchar, ObjGP.IS_TSP);
                        objDBAccess.AddParameterToCommand("@GP_LGCODE", DBFactoryParameterType.Int, ObjGP.GP_LGCODE);
                        objDBAccess.AddParameterToCommand("@GP_STATUS", DBFactoryParameterType.NVarchar, ObjGP.GP_STATUS);
                        objDBAccess.AddParameterToCommand("@IS_TRANSFER_LSG", DBFactoryParameterType.NVarchar, ObjGP.IS_TRANSFER_LSG);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }
                    if (result > 0)
                    {
                        transaction.Commit();
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                else if (MasterDataID == 56)
                {
                    DistrictData DistrictData = JsonConvert.DeserializeObject<DistrictData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (DistrictRajMasterData ObjDistrict in DistrictData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_DistrictData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ID", DBFactoryParameterType.Int, ObjDistrict.DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@DISTRICT_CODE", DBFactoryParameterType.NVarchar, ObjDistrict.DISTRICT_CODE);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ENG", DBFactoryParameterType.NVarchar, ObjDistrict.DISTRICT_ENG);
                        objDBAccess.AddParameterToCommand("@DISTRICT_MANGAL", DBFactoryParameterType.NVarchar, ObjDistrict.DISTRICT_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjDistrict.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjDistrict.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjDistrict.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjDistrict.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjDistrict.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@DIVISION_ID", DBFactoryParameterType.NVarchar, ObjDistrict.DIVISION_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjDistrict.REMARKS);
                        objDBAccess.AddParameterToCommand("@IS_TSP", DBFactoryParameterType.NVarchar, ObjDistrict.IS_TSP);
                        objDBAccess.AddParameterToCommand("@DISTRICT_LGCODE", DBFactoryParameterType.Int, ObjDistrict.DISTRICT_LGCODE);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 64)
                {
                    AssemblyData AssemblyData = JsonConvert.DeserializeObject<AssemblyData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (AssemblyRajMasterData ObjAssembly in AssemblyData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_BankData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@AC_ID", DBFactoryParameterType.Int, ObjAssembly.AC_ID);
                        objDBAccess.AddParameterToCommand("@AC_CODE", DBFactoryParameterType.NVarchar, ObjAssembly.AC_CODE);
                        objDBAccess.AddParameterToCommand("@AC_ENG", DBFactoryParameterType.NVarchar, ObjAssembly.AC_ENG);
                        objDBAccess.AddParameterToCommand("@AC_MANGAL", DBFactoryParameterType.NVarchar, ObjAssembly.AC_MANGAL);
                        objDBAccess.AddParameterToCommand("@SEAT", DBFactoryParameterType.NVarchar, ObjAssembly.SEAT);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjAssembly.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjAssembly.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjAssembly.VERSION);
                        objDBAccess.AddParameterToCommand("@IS_ACTIVE", DBFactoryParameterType.Int, ObjAssembly.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjAssembly.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@PC_ID", DBFactoryParameterType.Int, ObjAssembly.PC_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjAssembly.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 62)
                {
                    TehsilData TehsilData = JsonConvert.DeserializeObject<TehsilData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (TehsilRajMasterData ObjTehsil in TehsilData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_TehsilData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@TEHSIL_ID", DBFactoryParameterType.Int, ObjTehsil.TEHSIL_ID);
                        objDBAccess.AddParameterToCommand("@TEHSIL_CODE", DBFactoryParameterType.NVarchar, ObjTehsil.TEHSIL_CODE);
                        objDBAccess.AddParameterToCommand("@TEHSIL_ENG", DBFactoryParameterType.NVarchar, ObjTehsil.TEHSIL_ENG);
                        objDBAccess.AddParameterToCommand("@TEHSIL_MANGAL", DBFactoryParameterType.NVarchar, ObjTehsil.TEHSIL_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjTehsil.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjTehsil.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjTehsil.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjTehsil.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjTehsil.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ID", DBFactoryParameterType.Int, ObjTehsil.DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjTehsil.REMARKS);
                        objDBAccess.AddParameterToCommand("@IS_TSP", DBFactoryParameterType.NVarchar, ObjTehsil.IS_TSP);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 60)
                {
                    ILRData ILRData = JsonConvert.DeserializeObject<ILRData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (ILRRajMasterData ObjILR in ILRData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_ILRData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@ILR_ID", DBFactoryParameterType.Int, ObjILR.ILR_ID);
                        objDBAccess.AddParameterToCommand("@ILR_CODE", DBFactoryParameterType.NVarchar, ObjILR.ILR_CODE);
                        objDBAccess.AddParameterToCommand("@ILR_ENG", DBFactoryParameterType.NVarchar, ObjILR.ILR_ENG);
                        objDBAccess.AddParameterToCommand("@ILR_MANGAL", DBFactoryParameterType.NVarchar, ObjILR.ILR_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjILR.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjILR.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjILR.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjILR.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjILR.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@TEHSIL_ID", DBFactoryParameterType.Int, ObjILR.TEHSIL_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjILR.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }

                else if (MasterDataID == 61)
                {
                    PatwarData PatwarData = JsonConvert.DeserializeObject<PatwarData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (PatwarRajMasterData ObjPatwar in PatwarData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_PatwarData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@PATWAR_ID", DBFactoryParameterType.Int, ObjPatwar.PATWAR_ID);
                        objDBAccess.AddParameterToCommand("@PATWAR_CODE", DBFactoryParameterType.NVarchar, ObjPatwar.PATWAR_CODE);
                        objDBAccess.AddParameterToCommand("@PATWAR_ENG", DBFactoryParameterType.NVarchar, ObjPatwar.PATWAR_ENG);
                        objDBAccess.AddParameterToCommand("@PATWAR_MANGAL", DBFactoryParameterType.NVarchar, ObjPatwar.PATWAR_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjPatwar.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjPatwar.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjPatwar.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjPatwar.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjPatwar.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@ILR_ID", DBFactoryParameterType.Int, ObjPatwar.ILR_ID);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjPatwar.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 59)
                {
                    VillageData VillageData = JsonConvert.DeserializeObject<VillageData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (VillageRajMasterData ObjVillage in VillageData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_VillageData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@VILLAGE_ID", DBFactoryParameterType.Int, ObjVillage.VILLAGE_ID);
                        objDBAccess.AddParameterToCommand("@VILLAGE_CODE", DBFactoryParameterType.NVarchar, ObjVillage.VILLAGE_CODE);
                        objDBAccess.AddParameterToCommand("@VILLAGE_ENG", DBFactoryParameterType.NVarchar, ObjVillage.VILLAGE_ENG);
                        objDBAccess.AddParameterToCommand("@VILLAGE_MANGAL", DBFactoryParameterType.NVarchar, ObjVillage.VILLAGE_MANGAL);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjVillage.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjVillage.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjVillage.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjVillage.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjVillage.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@GP_ID", DBFactoryParameterType.Int, ObjVillage.GP_ID);
                        objDBAccess.AddParameterToCommand("@PATWAR_ID", DBFactoryParameterType.Int, ObjVillage.PATWAR_ID);
                        objDBAccess.AddParameterToCommand("@AC_ID", DBFactoryParameterType.Int, ObjVillage.AC_ID);
                        objDBAccess.AddParameterToCommand("@PS_ID", DBFactoryParameterType.Int, ObjVillage.GP_ID);
                        objDBAccess.AddParameterToCommand("@IS_TSP", DBFactoryParameterType.VARCHAR, ObjVillage.IS_TSP);
                        objDBAccess.AddParameterToCommand("@IS_SAHARIYA", DBFactoryParameterType.VARCHAR, ObjVillage.IS_SAHARIYA);
                        objDBAccess.AddParameterToCommand("@VILLAGE_LGCODE", DBFactoryParameterType.VARCHAR, ObjVillage.VILLAGE_LGCODE);
                        objDBAccess.AddParameterToCommand("@IS_TRANSFER_LSG", DBFactoryParameterType.Int, ObjVillage.IS_TRANSFER_LSG);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjVillage.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 197)
                {
                    PincodeData PincodeData = JsonConvert.DeserializeObject<PincodeData>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (PincodeDataRajMasterData ObjPincode in PincodeData.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_PincodeData", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@PINCODE_ID", DBFactoryParameterType.Int, ObjPincode.PINCODE_ID);
                        objDBAccess.AddParameterToCommand("@LOCALITY_NAME", DBFactoryParameterType.NVarchar, ObjPincode.LOCALITY_NAME);
                        objDBAccess.AddParameterToCommand("@OFFICE_NAME", DBFactoryParameterType.NVarchar, ObjPincode.OFFICE_NAME);
                        objDBAccess.AddParameterToCommand("@SUBDIST_NAME", DBFactoryParameterType.NVarchar, ObjPincode.SUBDIST_NAME);
                        objDBAccess.AddParameterToCommand("@PINCODE", DBFactoryParameterType.NVarchar, ObjPincode.PINCODE);
                        objDBAccess.AddParameterToCommand("@DISTRICT_NAME", DBFactoryParameterType.NVarchar, ObjPincode.DISTRICT_NAME);
                        objDBAccess.AddParameterToCommand("@STATE_NAME", DBFactoryParameterType.NVarchar, ObjPincode.STATE_NAME);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjPincode.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjPincode.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjPincode.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjPincode.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjPincode.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjPincode.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 71)
                {
                    SubDivision Sub_Division = JsonConvert.DeserializeObject<SubDivision>(EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (SubDivisionRajMasterData ObjSubdivision in Sub_Division.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_Subdivision", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@SUB_DIVISION_ID", DBFactoryParameterType.Int, ObjSubdivision.SUB_DIVISION_ID);
                        objDBAccess.AddParameterToCommand("@SUB_DIVISION_CODE", DBFactoryParameterType.NVarchar, ObjSubdivision.SUB_DIVISION_CODE);
                        objDBAccess.AddParameterToCommand("@SUB_DIVISION_ENG", DBFactoryParameterType.NVarchar, ObjSubdivision.SUB_DIVISION_ENG);
                        objDBAccess.AddParameterToCommand("@SUB_DIVISION_MANGAL", DBFactoryParameterType.NVarchar, ObjSubdivision.SUB_DIVISION_MANGAL);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ID", DBFactoryParameterType.Int, ObjSubdivision.DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjSubdivision.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjSubdivision.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjSubdivision.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjSubdivision.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjSubdivision.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjSubdivision.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
                else if (MasterDataID == 72)
                {
                    SubTehsil Sub_Tehsil = JsonConvert.DeserializeObject<SubTehsil> (EmpResponse);
                    objDBAccess.OpenConnection();
                    foreach (SubTehsilRajMasterData ObjSubTehsil in Sub_Tehsil.Data)
                    {
                        SqlCommand cmd = objDBAccess.CreateCommand("SaveRajMaster_SubTehsil", DBFactoryCommandType.PROCEDURE_COMMAND);
                        objDBAccess.AddParameterToCommand("@SUB_TEHSIL_ID", DBFactoryParameterType.Int, ObjSubTehsil.SUB_TEHSIL_ID);
                        objDBAccess.AddParameterToCommand("@SUB_TEHSIL_ENG", DBFactoryParameterType.NVarchar, ObjSubTehsil.SUB_TEHSIL_ENG);
                        objDBAccess.AddParameterToCommand("@SUB_TEHSIL_MANGAL", DBFactoryParameterType.NVarchar, ObjSubTehsil.SUB_TEHSIL_MANGAL);
                        objDBAccess.AddParameterToCommand("@DISTRICT_ID", DBFactoryParameterType.Int, ObjSubTehsil.DISTRICT_ID);
                        objDBAccess.AddParameterToCommand("@SUB_DIV", DBFactoryParameterType.Int, ObjSubTehsil.SUB_DIV);
                        objDBAccess.AddParameterToCommand("@TEHSIL_ID", DBFactoryParameterType.Int, ObjSubTehsil.TEHSIL_ID);
                        objDBAccess.AddParameterToCommand("@CREATION_DATE", DBFactoryParameterType.NVarchar, ObjSubTehsil.CREATION_DATE);
                        objDBAccess.AddParameterToCommand("@MODIFICATION_DATE", DBFactoryParameterType.NVarchar, ObjSubTehsil.MODIFICATION_DATE);
                        objDBAccess.AddParameterToCommand("@VERSION", DBFactoryParameterType.NVarchar, ObjSubTehsil.VERSION);
                        objDBAccess.AddParameterToCommand("@IsActive", DBFactoryParameterType.Int, ObjSubTehsil.IS_ACTIVE);
                        objDBAccess.AddParameterToCommand("@IS_DELETED", DBFactoryParameterType.NVarchar, ObjSubTehsil.IS_DELETED);
                        objDBAccess.AddParameterToCommand("@REMARKS", DBFactoryParameterType.NVarchar, ObjSubTehsil.REMARKS);
                        objDBAccess.AddParameterToCommand("@IsInsert", DBFactoryParameterType.NVarchar, IsModifyDate);
                        result = Convert.ToInt64(cmd.ExecuteNonQuery());
                    }

                }
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                objILogger.ErrorHandle(new ErrorLogEntity() { PageName = "AgriIfarms.Models.AgriMaster", FunctionName = "SaveRajMasterData(string GPsIDList)##" + MasterDataID.ToString() }, ex);
            }
            finally
            {
                objDBAccess.CloseConnection();
            }
            return result.ToString();
        }


        #region Classes
        class BankData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<BankRajMasterData> Data { get; set; }
        }

        class BankBranchData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<BankBranchRajMasterData> Data { get; set; }
        }
        class DivisionData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<DivisionRajMasterData> Data { get; set; }
        }
        class GPData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<GPRajMasterData> Data { get; set; }
        }
        class DistrictData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<DistrictRajMasterData> Data { get; set; }
        }
        class AssemblyData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<AssemblyRajMasterData> Data { get; set; }
        }
        class TehsilData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<TehsilRajMasterData> Data { get; set; }
        }
        class BlockData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<BlockRajMasterData> Data { get; set; }
        }
        class CityData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<CityRajMasterData> Data { get; set; }
        }
        class StateData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<StateRajMasterData> Data { get; set; }
        }
        class ILRData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<ILRRajMasterData> Data { get; set; }
        }
        public class PatwarData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<PatwarRajMasterData> Data { get; set; }
        }
        public class VillageData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<VillageRajMasterData> Data { get; set; }
        }
        public class PincodeData
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<PincodeDataRajMasterData> Data { get; set; }
        }
        public class SubDivision
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<SubDivisionRajMasterData> Data { get; set; }
        }
        public class SubTehsil
        {
            public string Message { get; set; }
            public bool IsSuccess { get; set; }
            public int TotalRecordsCount { get; set; }
            public List<SubTehsilRajMasterData> Data { get; set; }
        }
        public class PatwarRajMasterData
        {
            public int PATWAR_ID { get; set; }
            public string PATWAR_CODE { get; set; }
            public string PATWAR_ENG { get; set; }
            public string PATWAR_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int ILR_ID { get; set; }
            public string REMARKS { get; set; }
        }
        public class ILRRajMasterData
        {
            public int ILR_ID { get; set; }
            public string ILR_CODE { get; set; }
            public string ILR_ENG { get; set; }
            public string ILR_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int TEHSIL_ID { get; set; }
            public string REMARKS { get; set; }
        }
        class StateRajMasterData
        {
            public int STATE_ID { get; set; }
            public int STATE_CODE { get; set; }
            public string STATE_ENG { get; set; }
            public string STATE_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public string CAPITAL { get; set; }
            public string REMARKS { get; set; }
            public string IS_STATE_UT { get; set; }
        }
        class BlockRajMasterData
        {
            public int BLOCK_ID { get; set; }
            public string BLOCK_CODE { get; set; }
            public string BLOCK_ENG { get; set; }
            public string BLOCK_MANGAL { get; set; }
            public string BLOCK_STATUS { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int DISTRICT_ID { get; set; }
            public string REMARKS { get; set; }
            public string IS_TSP { get; set; }
            public string BLOCK_LGCODE { get; set; }
        }

        class CityRajMasterData
        {
            public int CITY_ID { get; set; }
            public string CITY_CODE { get; set; }
            public string CITY_ENG { get; set; }
            public string CITY_MANGAL { get; set; }
            public string CITY_TYPE { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int DISTRICT_ID { get; set; }
            public string REMARKS { get; set; }
            public int CITY_CATEGORY_ID { get; set; }
            public string OLD_DISTRICT_ID { get; set; }
        }

        class BankRajMasterData
        {
            public string BANK_ID { get; set; }
            public string BANK_NAME { get; set; }
            public string BANKNAME_MANGAL { get; set; }
            public string ABBREVIATION { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string MINLENGTH { get; set; }
            public string MAXLENGTH { get; set; }
            public string VERSION { get; set; }
            public string IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public string REMARKS { get; set; }
            public string BANK_TYPE { get; set; }
        }

        class BankBranchRajMasterData
        {
            public string BANK_BRANCH_ID { get; set; }
            public string BRANCH_ADDRESS { get; set; }
            public string IFSC_CODE { get; set; }
            public string MICR { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public string IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public string BANK_ID { get; set; }
            public string DISTRICT_ID { get; set; }
            public string REMARKS { get; set; }
            public string STATE_ID { get; set; }
            public string BRANCH { get; set; }
        }


        class DivisionRajMasterData
        {
            public int DIVISION_ID { get; set; }
            public string DIVISION_CODE { get; set; }
            public string DIVISION_ENG { get; set; }
            public string DIVISION_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public string REMARKS { get; set; }
        }
        class GPRajMasterData
        {
            public int GP_ID { get; set; }
            public string GP_CODE { get; set; }
            public string GP_ENG { get; set; }
            public string GP_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int BLOCK_ID { get; set; }
            public string REMARKS { get; set; }
            public string IS_TSP { get; set; }
            public int? GP_LGCODE { get; set; }
            public string GP_STATUS { get; set; }
            public int IS_TRANSFER_LSG { get; set; }
        }
        class DistrictRajMasterData
        {
            public int DISTRICT_ID { get; set; }
            public string DISTRICT_CODE { get; set; }
            public string DISTRICT_ENG { get; set; }
            public string DISTRICT_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int DIVISION_ID { get; set; }
            public string REMARKS { get; set; }
            public string IS_TSP { get; set; }
            public string DISTRICT_LGCODE { get; set; }
        }
        class AssemblyRajMasterData
        {
            public int AC_ID { get; set; }
            public string AC_CODE { get; set; }
            public string AC_ENG { get; set; }
            public string AC_MANGAL { get; set; }
            public string SEAT { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int PC_ID { get; set; }
            public string REMARKS { get; set; }
        }
        public class TehsilRajMasterData
        {
            public int TEHSIL_ID { get; set; }
            public string TEHSIL_CODE { get; set; }
            public string TEHSIL_ENG { get; set; }
            public string TEHSIL_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int DISTRICT_ID { get; set; }
            public string REMARKS { get; set; }
            public string IS_TSP { get; set; }
        }

        public class VillageRajMasterData
        {
            public int? VILLAGE_ID { get; set; }
            public string VILLAGE_CODE { get; set; }
            public string VILLAGE_ENG { get; set; }
            public string VILLAGE_MANGAL { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public double? VERSION { get; set; }
            public int? IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public int? GP_ID { get; set; }
            public int? PATWAR_ID { get; set; }
            public int? AC_ID { get; set; }
            public string REMARKS { get; set; }
            public int? PS_ID { get; set; }
            public string IS_TSP { get; set; }
            public string IS_SAHARIYA { get; set; }
            public int? VILLAGE_LGCODE { get; set; }
            public int? IS_TRANSFER_LSG { get; set; }
        }

        public class PincodeDataRajMasterData
        {
            public int PINCODE_ID { get; set; }
            public string LOCALITY_NAME { get; set; }
            public string OFFICE_NAME { get; set; }
            public string PINCODE { get; set; }
            public string SUBDIST_NAME { get; set; }
            public string DISTRICT_NAME { get; set; }
            public string STATE_NAME { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public int IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public string REMARKS { get; set; }
        }
        public class SubDivisionRajMasterData
        {
            public int SUB_DIVISION_ID { get; set; }
            public string SUB_DIVISION_CODE { get; set; }
            public string SUB_DIVISION_ENG { get; set; }
            public string SUB_DIVISION_MANGAL { get; set; }
            public int DISTRICT_ID { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public string IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public string REMARKS { get; set; }

            
        }
        public class SubTehsilRajMasterData
        {
            public int SUB_TEHSIL_ID { get; set; }
            public string SUB_TEHSIL_ENG { get; set; }
            public string SUB_TEHSIL_MANGAL { get; set; }
            public int DISTRICT_ID { get; set; }
            public int SUB_DIV { get; set; }
            public int TEHSIL_ID { get; set; }
            public string CREATION_DATE { get; set; }
            public string MODIFICATION_DATE { get; set; }
            public string VERSION { get; set; }
            public string IS_ACTIVE { get; set; }
            public string IS_DELETED { get; set; }
            public string REMARKS { get; set; }
        }
        #endregion

    }
}