using T1;

List<Person> persons = new List<Person>();
Student pr1 = new Student("Abubakr");
Student pr2 = new Student("Muhammad");
Teacher th1 = new Teacher("Bahrom");
persons.Add(pr1);
persons.Add(pr2);
persons.Add(th1);
System.Console.WriteLine(pr1.Study());
System.Console.WriteLine(pr2.Study());
System.Console.WriteLine(th1.Explain());