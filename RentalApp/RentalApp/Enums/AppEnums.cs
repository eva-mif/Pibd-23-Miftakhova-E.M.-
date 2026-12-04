using System;

namespace RentalApp.Enums
{
    public enum EmployeePost
    {
        None = 0,
        Consultant = 1,
        SeniorConsultant = 2,
        Manager = 3
    }
    [Flags]
    public enum MediaFormat
    {
        None = 0,
        CD = 1,
        DVD = 2,
        BluRay = 4
    }
}