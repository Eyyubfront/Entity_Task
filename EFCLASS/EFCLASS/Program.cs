using EFCLASS.Class_System;
using EFCLASS.DAL;

class Program
{
    static  void Main(string[] args)
    {


        //void AddStudent(Student student)
        //{
        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        context.Students.Add(student);
        //        context.SaveChanges();
        //        Console.WriteLine("Student added successfully.");
        //    }        
        //}

        //void GetAllStudents()
        //{
        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var students = context.Students.ToList();
        //        foreach (var student in students)
        //        {
        //            Console.WriteLine($"ID: {student.Id}, Name: {student.FirstName} {student.LastName}, Age: {student.Age}");
        //        }
        //    }
        //}
        //void StudentDelete(int id)
        //{

        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var students = context.Students.ToList();
        //        var student = students.FirstOrDefault(s => s.Id == id);
        //        if (student != null)
        //        {
        //            context.Students.Remove(student);
        //            context.SaveChanges();
        //            Console.WriteLine("Student deleted successfully.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Student not found.");
        //        }
        //    }

        //}







        //void UpdateStudent(int id)
        //{

        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var students = context.Students.ToList();
        //        var student = students.FirstOrDefault(s => s.Id == id);
        //        if (student != null)
        //        {
        //            Console.WriteLine("Enter new first name:");
        //            string newFirstName = Console.ReadLine();
        //            student.FirstName = newFirstName;
        //            Console.WriteLine("Enter new last name:");
        //            string newLastName = Console.ReadLine();
        //            student.LastName = newLastName;
        //            Console.WriteLine("Enter new age:");
        //            int newAge = int.Parse(Console.ReadLine());
        //            student.Age = newAge;
        //            context.SaveChanges();
        //            Console.WriteLine("Student update successfully.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Student not found.");
        //        }
        //    }

        //}






        //StudentDelete(10);

        //AddStudent(new Student
        //{
        //    FirstName = "Eyyub",
        //    LastName = "Bayramov",
        //    Age = 20
        //});
        //AddStudent(new Student
        //{
        //    FirstName = "Emin",
        //    LastName = "Aliyev",
        //    Age = 20
        //});
        //GetAllStudents();
        //UpdateStudent(11);










        //void AddTeacher(Teacher teacher)
        //{
        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        context.Teachers.Add(teacher);
        //        context.SaveChanges();
        //        Console.WriteLine("Teacher added successfully.");
        //    }
        //}

        //void GetAllTeacher()
        //{
        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var teachers = context.Teachers.ToList();
        //        foreach (var teacher in teachers)
        //        {
        //            Console.WriteLine($"ID: {teacher.Id}, Name: {teacher.FirstName} {teacher.LastName}");
        //        }
        //    }
        //}
        //void TeacherDelete(int id)
        //{

        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var teachers = context.Teachers.ToList();
        //        var teacher = teachers.FirstOrDefault (t=>t.Id==id);
        //        if (teacher != null)
        //        {
        //            context.Teachers.Remove(teacher);
        //            context.SaveChanges();
        //            Console.WriteLine("Student deleted successfully.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Student not found.");
        //        }
        //    }

        //}





        //void UpdateTeacher(int id)
        //{

        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var teachers = context.Teachers.ToList();
        //        var teacher = teachers.FirstOrDefault(s => s.Id == id);
        //        if (teacher != null)
        //        {
        //            Console.WriteLine("Enter new first name:");
        //            string newTeachFirstName = Console.ReadLine();
        //            teacher.FirstName = newTeachFirstName;
        //            Console.WriteLine("Enter new last name:");
        //            string newTeachLastName = Console.ReadLine();
        //            teacher.LastName = newTeachLastName;
        //            Console.WriteLine("Enter new age:");
        //            int newTeachAge = int.Parse(Console.ReadLine());
        //            teacher.Age = newTeachAge;
        //            context.SaveChanges();
        //            Console.WriteLine("Teacher update successfully.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Teacher not found.");
        //        }
        //    }

        //}

















        //void AddGroup(Group group)
        //{
        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        context.Groups.Add(group);
        //        context.SaveChanges();
        //        Console.WriteLine("Group added successfully.");
        //    }
        //}

        //void GetAllGroup()
        //{
        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var groups = context.Groups.ToList();
        //        foreach (var group in groups)
        //        {
        //            Console.WriteLine($"ID: {group.Id}, Name: {group.Name} {group.Description}");
        //        }
        //    }
        //}
        //void GroupDelete(int id)
        //{

        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var groups = context.Groups.ToList();
        //        var group = groups.FirstOrDefault (t=>t.Id==id);
        //        if (group != null)
        //        {
        //            context.Groups.Remove(group);
        //            context.SaveChanges();
        //            Console.WriteLine("Group deleted successfully.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Student not found.");
        //        }
        //    }

        //}








        //void UpdateGroup(int id)
        //{

        //    using (AppDBContext context = new AppDBContext())
        //    {
        //        var gorups = context.Groups.ToList();
        //        var gorup= gorups.FirstOrDefault(s => s.Id == id);
        //        if (gorup != null)
        //        {
        //            Console.WriteLine("Enter new first name:");
        //            string newGroupName = Console.ReadLine();
        //            gorup.Name = newGroupName;
        //            Console.WriteLine("Enter new last name:");
        //            string newGroupDescrip = Console.ReadLine();
        //            gorup.Description = newGroupDescrip;
        //            context.SaveChanges();
        //            Console.WriteLine("Group update successfully.");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Group not found.");
        //        }
        //    }

        //}



































        //TeacherDelete(10);

        //AddTeacher(new Teacher
        //{
        //    FirstName = "Emin",
        //    LastName = "Memmedov",
        //    Age = 25
        //});
        //AddTeacher(new Teacher
        //{
        //    FirstName = "Asif",
        //    LastName = "Text",
        //    Age = 29
        //});
        //GetAllTeacher();
        //UpdateTeacher();



        //GroupDelete(10);

        //AddGroup(new Group
        //{
        //    FirstName = "Eyyub",
        //    LastName = "Bayramov",
        //    Age = 20
        //});
        //AddGroup(new Group
        //{
        //    FirstName = "Emin",
        //    LastName = "Aliyev",
        //    Age = 20
        //});
        //GetAllGroup();
        //UpdateGroup();






    }

  
}