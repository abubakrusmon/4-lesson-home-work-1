using models;

Person[] people = new Person[3];

Console.Write("Введите имя первого студента: ");
string? name1 = Console.ReadLine();
people[0] = new Student(name1);

Console.Write("Введите имя первого студента: ");
string? name2 = Console.ReadLine();
people[1] = new Student(name2);

Console.Write("Введите имя учителя: ");
string? name3 = Console.ReadLine();
people[2] = new Teacher(name3);

((Teacher)people[2]).Explain();
((Student)people[0]).Study();
((Student)people[1]).Study();

