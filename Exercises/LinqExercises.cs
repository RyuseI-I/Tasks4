using LinqConsoleLab.EN.Data;
 
namespace LinqConsoleLab.EN.Exercises;
 
public sealed class LinqExercises
{
    ///Task01:Students from Warsaw (WHERE City = 'Warsaw')
    public IEnumerable<string> Task01_StudentsFromWarsaw()
    {
        return UniversityData.Students
            .Where(s => s.City == "Warsaw")
            .Select(s => $"{s.IndexNumber} | {s.FirstName} {s.LastName} | {s.City}");
    }
 
    ///Task02:Project only email addresses (SELECT Email FROM Students)
    public IEnumerable<string> Task02_StudentEmailAddresses()
    {
        return UniversityData.Students
            .Select(s => s.Email);
    }
 
    ///Task03:Sort by LastName, then FirstName
    public IEnumerable<string> Task03_StudentsSortedAlphabetically()
    {
        return UniversityData.Students
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Select(s => $"{s.IndexNumber} | {s.FirstName} {s.LastName}");
    }
 
    ///Task04:FirstOrDefault for Analytics category
    public IEnumerable<string> Task04_FirstAnalyticsCourse()
    {
        var course = UniversityData.Courses
            .FirstOrDefault(c => c.Category == "Analytics");
 
        if (course is null)
            return ["No Analytics course found."];
 
        return [$"{course.Title} | start: {course.StartDate:yyyy-MM-dd}"];
    }
 
    ///Task05:Any inactive enrollment?
    public IEnumerable<string> Task05_IsThereAnyInactiveEnrollment()
    {
        bool hasInactive = UniversityData.Enrollments.Any(e => !e.IsActive);
        return [$"Any inactive enrollment: {hasInactive}"];
    }
 
    ///Task06:All lecturers have department?
    public IEnumerable<string> Task06_DoAllLecturersHaveDepartment()
    {
        bool allHaveDepartment = UniversityData.Lecturers
            .All(l => !string.IsNullOrWhiteSpace(l.Department));
        return [$"All lecturers have a department: {allHaveDepartment}"];
    }
 
    ///Task07:Count active enrollments
    public IEnumerable<string> Task07_CountActiveEnrollments()
    {
        int count = UniversityData.Enrollments.Count(e => e.IsActive);
        return [$"Active enrollments: {count}"];
    }
 
    ///Task08:Distinct cities, sorted
    public IEnumerable<string> Task08_DistinctStudentCities()
    {
        return UniversityData.Students
            .Select(s => s.City)
            .Distinct()
            .OrderBy(city => city);
    }
 
    ///Task09:3 newest enrollments (OrderByDescending + Take)
    public IEnumerable<string> Task09_ThreeNewestEnrollments()
    {
        return UniversityData.Enrollments
            .OrderByDescending(e => e.EnrollmentDate)
            .Take(3)
            .Select(e => $"{e.EnrollmentDate:yyyy-MM-dd} | StudentId: {e.StudentId} | CourseId: {e.CourseId}");
    }
 
    ///Task10:Page 2 of courses (Skip + Take), ordered by Title
    public IEnumerable<string> Task10_SecondPageOfCourses()
    {
        const int pageSize = 2;
        const int pageNumber = 2;
 
        return UniversityData.Courses
            .OrderBy(c => c.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => $"{c.Title} | {c.Category}");
    }
 
    ///Task11:Join Students with Enrollments
    public IEnumerable<string> Task11_JoinStudentsWithEnrollments()
    {
        return UniversityData.Students
            .Join(
                UniversityData.Enrollments,
                s => s.Id,
                e => e.StudentId,
                (s, e) => $"{s.FirstName} {s.LastName} | enrolled: {e.EnrollmentDate:yyyy-MM-dd}");
    }
 
    ///Task12:SelectMany – flatten student-course pairs
    public IEnumerable<string> Task12_StudentCoursePairs()
    {
        return UniversityData.Students
            .SelectMany(
                s => UniversityData.Enrollments
                    .Where(e => e.StudentId == s.Id)
                    .Join(
                        UniversityData.Courses,
                        e => e.CourseId,
                        c => c.Id,
                        (e, c) => $"{s.FirstName} {s.LastName} | {c.Title}"));
    }
 
    ///Task13:GroupBy course – count enrollments per course
    public IEnumerable<string> Task13_GroupEnrollmentsByCourse()
    {
        return UniversityData.Enrollments
            .Join(
                UniversityData.Courses,
                e => e.CourseId,
                c => c.Id,
                (e, c) => c.Title)
            .GroupBy(title => title)
            .Select(g => $"{g.Key} | enrollments: {g.Count()}");
    }
 
    ///Task14:Average grade per course (ignoring nulls)
    public IEnumerable<string> Task14_AverageGradePerCourse()
    {
        return UniversityData.Enrollments
            .Where(e => e.FinalGrade.HasValue)
            .Join(
                UniversityData.Courses,
                e => e.CourseId,
                c => c.Id,
                (e, c) => new { c.Title, e.FinalGrade })
            .GroupBy(x => x.Title)
            .Select(g => $"{g.Key} | avg grade: {g.Average(x => x.FinalGrade!.Value):F2}");
    }
 
    ///Task15:GroupJoin (LEFT JOIN) – lecturer course counts
    public IEnumerable<string> Task15_LecturersAndCourseCounts()
    {
        return UniversityData.Lecturers
            .GroupJoin(
                UniversityData.Courses,
                l => l.Id,
                c => c.LecturerId,
                (l, courses) => $"{l.FirstName} {l.LastName} | courses: {courses.Count()}");
    }
 
    ///Task16:Max grade per student (only graded enrollments)
    public IEnumerable<string> Task16_HighestGradePerStudent()
    {
        return UniversityData.Students
            .Join(
                UniversityData.Enrollments.Where(e => e.FinalGrade.HasValue),
                s => s.Id,
                e => e.StudentId,
                (s, e) => new { Student = s, e.FinalGrade })
            .GroupBy(x => x.Student)
            .Select(g => $"{g.Key.FirstName} {g.Key.LastName} | max grade: {g.Max(x => x.FinalGrade!.Value):F1}");
    }
 
    // ── CHALLENGES ───────────────────────────────────────────────────────────
 
    ///Challenge01:Students with > 1 active enrollment (HAVING COUNT(*) > 1)
    public IEnumerable<string> Challenge01_StudentsWithMoreThanOneActiveCourse()
    {
        return UniversityData.Students
            .Join(
                UniversityData.Enrollments.Where(e => e.IsActive),
                s => s.Id,
                e => e.StudentId,
                (s, e) => s)
            .GroupBy(s => s)
            .Where(g => g.Count() > 1)
            .Select(g => $"{g.Key.FirstName} {g.Key.LastName} | active courses: {g.Count()}");
    }
 
    ///Challenge02:Courses starting April 2026 with zero final grades
    public IEnumerable<string> Challenge02_AprilCoursesWithoutFinalGrades()
    {
        return UniversityData.Courses
            .Where(c => c.StartDate.Year == 2026 && c.StartDate.Month == 4)
            .Where(c => !UniversityData.Enrollments
                .Where(e => e.CourseId == c.Id)
                .Any(e => e.FinalGrade.HasValue))
            .Select(c => $"{c.Title} | start: {c.StartDate:yyyy-MM-dd} | no grades yet");
    }
 
    ///Challenge03:Average grade per lecturer across all their courses
    public IEnumerable<string> Challenge03_LecturersAndAverageGradeAcrossTheirCourses()
    {
        return UniversityData.Lecturers
            .Select(l =>
            {
                var grades = UniversityData.Courses
                    .Where(c => c.LecturerId == l.Id)
                    .SelectMany(c => UniversityData.Enrollments
                        .Where(e => e.CourseId == c.Id && e.FinalGrade.HasValue)
                        .Select(e => e.FinalGrade!.Value))
                    .ToList();
 
                string avg = grades.Count > 0 ? grades.Average().ToString("F2") : "no grades";
                return $"{l.FirstName} {l.LastName} | avg grade: {avg}";
            });
    }
 
    ///Challenge04:Cities ranked by active enrollment count DESC
    public IEnumerable<string> Challenge04_CitiesAndActiveEnrollmentCounts()
    {
        return UniversityData.Students
            .Join(
                UniversityData.Enrollments.Where(e => e.IsActive),
                s => s.Id,
                e => e.StudentId,
                (s, e) => s.City)
            .GroupBy(city => city)
            .OrderByDescending(g => g.Count())
            .Select(g => $"{g.Key} | active enrollments: {g.Count()}");
    }
 
    private static NotImplementedException NotImplemented(string methodName)
    {
        return new NotImplementedException(
            $"Complete method {methodName} in Exercises/LinqExercises.cs and run the command again.");
    }
}