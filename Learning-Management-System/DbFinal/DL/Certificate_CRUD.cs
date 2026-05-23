using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbFinal.BL;
using DbFinal.Reports.BL;

namespace DbFinal.DL
{
    internal class Certificate_CRUD
    {

        public static DataTable GetCertificates(int userID)
        {
            string query = $@"SELECT 
    c.CertificateID,
    c.DateIssued,
    c.Grade,
    u.FullName AS IssuedBy,
    l.Description AS CertificateStatus,
    co.CourseName
FROM 
    certificates c
    LEFT JOIN users u ON u.UserID = c.IssuedBy
    LEFT JOIN lookup l ON l.lookup_id = c.CertificateStatusID AND l.category = 'Certificate Status'
    LEFT JOIN courses co ON co.CourseID = c.CourseID
WHERE 
    c.StudentID = {userID};
";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetIssuedCertificates(int userID)
        {
            string query = $"call stp_GetIssuedCertificatesByStudentID({userID});";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetIssuedCertificatesForTeacher(int userID)
        {
            string query = $@" SELECT 
        u.FullName AS StudentName,
        c.CertificateID,
        c.DateIssued,
        c.Grade,
        l.Description AS CertificateStatus,
        co.CourseName
        FROM certificates c
        JOIN 
             users u ON c.StudentID = u.UserID
        JOIN lookup l ON l.lookup_id = c.CertificateStatusID
        JOIN courses co ON co.CourseID = c.CourseID
        WHERE 
        c.IssuedBy = {userID}
        AND c.CertificateStatusID=4";
            return DatabaseHelper.Instance.GetDataTable(query);
        }
        public static DataTable GetPendingCertificatesForTeacher(int userID)
        {
            string query = $@"
                SELECT 
                    c.CertificateID,
                    u.FullName AS StudentName,
                    cr.CourseName,
                    c.DateIssued,
                    c.Grade,
                    l.Description AS CertificateStatus
                FROM 
                    certificates c
                JOIN 
                    users u ON c.StudentID = u.UserID
                JOIN 
                    courses cr ON c.CourseID = cr.CourseID
                JOIN 
                    course_teachers ct ON c.CourseID = ct.CourseID
                JOIN 
                    lookup l ON l.lookup_id = c.CertificateStatusID
                WHERE 
                    (c.CertificateStatusID = 3 OR c.CertificateStatusID = 5)
                    AND ct.TeacherID = {userID}
                ORDER BY 
                    l.lookup_id;";



            ;
            return DatabaseHelper.Instance.GetDataTable(query);
        }

        public static void IssueCertificate(int CertificateId)
        {
            string updateQuery = $"UPDATE certificates SET CertificateStatusID = 4, IssuedBy = {LoggedInUser.userID},DateIssued='{DateTime.Now: yyyy-MM-dd}' " +
                                 $"WHERE CertificateID = {CertificateId}";
            DatabaseHelper.Instance.Update(updateQuery);
        }

        public static void RejectCertificate(int CertificateId)
        {
            string updateQuery = $"UPDATE certificates SET CertificateStatusID = 5, IssuedBy = {LoggedInUser.userID},DateIssued='{DateTime.Now: yyyy-MM-dd}' " +
                                 $"WHERE CertificateID = {CertificateId}";
            DatabaseHelper.Instance.Update(updateQuery);
        }
        public static List<Certificate_Report> GetCertificateReportRows(int studentId, int certificateId)
        {
            string query = $@"
    SELECT 
        u.FullName AS StudentName,
        c.CourseName,
        cert.Grade,
        issuedBy.FullName AS IssuedBy,
        cert.DateIssued
    FROM certificates cert
    JOIN users u ON cert.StudentID = u.UserID
    JOIN courses c ON cert.CourseID = c.CourseID
    JOIN users issuedBy ON cert.IssuedBy = issuedBy.UserID
    WHERE cert.CertificateID = {certificateId}
      AND cert.StudentID = {studentId}";

            DataTable dt = DatabaseHelper.Instance.GetDataTable(query);

            List<Certificate_Report> list = new List<Certificate_Report>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Certificate_Report
                {
                    StudentName = row["StudentName"].ToString(),
                    CourseName = row["CourseName"].ToString(),
                    Grade = row["Grade"].ToString(),
                    IssuedBy = row["IssuedBy"].ToString(),
                    IssuedDate = Convert.ToDateTime(row["DateIssued"])
                });
            }

            return list;
        }

    }
}
