#include <iostream>
#include <string>

using namespace std;

struct Person {
    string FirstName;
    string LastName;
    int Age;
};

const int PeopleCount = 5;

// Создает массив указателей на объекты Person и заполняет их данными
Person** CreatePeopleArray() {
    Person** people = new Person * [PeopleCount];

    people[0] = new Person();
    people[0]->FirstName = "Casey";
    people[0]->LastName = "Aguilar";
    people[0]->Age = 30;

    people[1] = new Person();
    people[1]->FirstName = "Brock";
    people[1]->LastName = "Curtis";
    people[1]->Age = 19;

    people[2] = new Person();
    people[2]->FirstName = "Blake";
    people[2]->LastName = "Diaz";
    people[2]->Age = 21;

    people[3] = new Person();
    people[3]->FirstName = "Cristian";
    people[3]->LastName = "Evans";
    people[3]->Age = 55;

    people[4] = new Person();
    people[4]->FirstName = "Les";
    people[4]->LastName = "Foss";
    people[4]->Age = 4;

    return people;
}

// Выводит информацию об одном человеке
void WritePerson(Person* person) {
    if (person != nullptr) {
        cout << "First Name: " << person->FirstName
            << "; Last Name: " << person->LastName
            << "; Age: " << person->Age << endl;
    }
}

// Очищает память одного человека
void ClearPerson(Person* person) {
    delete person;
}

// Очищает память всего массива
void ClearPeople(Person** people, int itemsCount) {
    for (int i = 0; i < itemsCount; i++) {
        ClearPerson(people[i]);
    }
    delete[] people;
}

void Task1_FindPersonByLastName() {
    // Создаем массив
    Person** people = CreatePeopleArray();

    // Выводим исходный массив на экран
    cout << "Task 1 - Find Person by Last Name" << endl;
    for (int i = 0; i < PeopleCount; i++) {
        WritePerson(people[i]);
    }

    // Запрашиваем фамилию для поиска
    string lastName;
    cout << "\nEnter last name: ";
    cin >> lastName;

    // Переменная для хранения индекса найденного человека
    int foundIndex = -1; 

    for (int i = 0; i < PeopleCount; i++) {
        if (people[i]->LastName == lastName) {
            foundIndex = i;
            break;
        }
    }

    // Выводим результат поиска
    if (foundIndex == -1) {
        cout << "Could not find a person by last name: " << lastName << endl;
    }
    else {
        cout << "A person's last name " << lastName
            << " was found. Its index in the array is " << foundIndex << endl;
    }

    // Освобождаем память
    ClearPeople(people, PeopleCount);
}
int main()
{
    Task1_FindPersonByLastName();

    return 0;
}
