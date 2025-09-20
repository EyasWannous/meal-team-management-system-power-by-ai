namespace MEALTeam.Analyses;

public enum AnalysisType
{
    Descriptive = 0,   // Summarizes data (what happened)
    Diagnostic = 1,    // Explains causes (why it happened)
    Predictive = 2,    // Forecasts future outcomes
    Prescriptive = 3,  // Suggests actions to take
    Impact = 4,        // Focuses on program/project impact
    Comparative = 5,   // Compares groups, projects, or time periods
    Thematic = 6       // Focused on specific themes (e.g. gender, protection, etc.)
}