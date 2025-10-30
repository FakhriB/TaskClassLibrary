using Models;

Employee employee = new Employee("Ehber", false, 5500);
Employee employee1 = new Employee("Terlan", true, 3500);

Assistant assistant = new Assistant();
assistant.GetFeedBack(employee);
assistant.GetFeedBack(employee1);