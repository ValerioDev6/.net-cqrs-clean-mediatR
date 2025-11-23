namespace CLINICA.Utilities.Constants;

public class SP
{
    #region StoreProcedures Analysis
    public const string uspAnalysisList = "uspAnalysisList";
    public const string uspAnalysisById = "uspAnalysisById";
    public const string uspAnalysisRemove = "uspAnalysisRemove";
    public const string uspAnalysisChangeState = "uspAnalysisChangeState";
    public const string uspAnalysisRegister = "uspAnalysisRegister";
    public const string uspAnalysisUpdate = "uspAnalysisUpdate";
    #endregion

    #region StoreProcedures Exams

    public const string uspExamList = "uspExamList";
    public const string uspExamById = "uspExamById";
    public const string uspExamRegister = "uspExamRegister";
    public const string uspExamEdit = "uspExamEdit";
    public const string uspExamRemove = "uspExamRemove";
    public const string uspExamChangeState = "uspExamChangeState";

    #endregion

    #region StoreProcedures Patients

    public const string uspPatientList = "uspPatientList";
    public const string uspPatientById = "uspPatientById";
    public const string uspPatientRegister = "uspPatientRegister";
    public const string uspPatientEdit = "uspPatientEdit";
    public const string uspPatientRemove = "uspPatientRemove";
    public const string uspPatientChangeState = "uspPatientChangeState";

    #endregion

    #region Store Precedures Medics
    public const string uspMedicsList = "uspMedicsList";
    public const string uspMedicById = "uspMedicById";
    public const string uspMedicResiter = "uspMedicResiter";
    public const string uspMedicEdit = "uspMedicEdit";
    public const string uspMedicRemove = "uspMedicRemove";
    public const string uspMedicChangeState = "uspMedicChangeState";

    #endregion

    #region  Store procedures TakeExams
    public const string uspTakeExamList = "uspTakeExamList";
    #endregion

    #region Store procedures Results
    public const string uspResultsList = "uspResultsList";
    #endregion

    #region Store Procedures Users
    public const string uspUserRegister = "uspUserRegister";
    public const string uspUserByEmail = "uspUserByEmail";
    #endregion
}
