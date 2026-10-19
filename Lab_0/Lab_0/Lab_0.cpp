#include <iostream>
#include <cmath>

using namespace std;
// Задание 3
double GetPower(double base, int exponent)
{
    return pow(base, exponent);
}
// Задание 3
void DemoGetPower(double base, int exponent)
{
    double result = GetPower(base, exponent);
    cout << base << " ^ " << exponent << " = " << result << endl;
}
// Задание 3
void RoundToTens(int& value)
{
    int remainder = value % 10;
    if (remainder >= 5)
    {
        value = (value / 10 + 1) * 10;
    }
    else
    {
        value = (value / 10) * 10;
    }
}

void Foo(double a)
{
    cout << "Address of a in Foo(): " << &a << endl;
    cout << "Value of a in Foo(): " << a << endl;

    a = 15.0;
    cout << "New value of a in Foo(): " << a << endl;
}
//Задание 1
void Breakpoints()
{
    double add = 1;
    double sum = 0.0;
    for (int i = 0; i < 10; i++)
    {


        sum += add * i;
        add *= 1.1;
    }
    cout << "Total sum is " << sum << endl;
}


int main()
{
    // Вывод задания 1
    Breakpoints();
    // Вывод задания 2
    int arr[10] = { 12, 21, 119, -80, 300, 75, 81, -8, 47, 31 };
    cout << "Source array is:" << endl;
    for (int i = 0; i < 10; i++) {
        cout << arr[i] << " ";
    }
    cout << endl;
    for (int i = 0; i < 9; i++) {
        for (int j = 0; j < 9 - i; j++) {
            if (arr[j] > arr[j + 1]) {
                int temp = arr[j];
                arr[j] = arr[j + 1];
                arr[j + 1] = temp;
            }
        }
    }
    cout << "Sorted array is:" << endl;
    for (int i = 0; i < 10; i++) {
        cout << arr[i] << " ";
    }
    cout << endl;
    // Вывод задания 3
    DemoGetPower(2.0, 5);
    DemoGetPower(3.0, 4);
    DemoGetPower(-2.0, 5);
    cout << endl;
    // Вывод задания 3
    int number = 14;
    cout << "For " << number << " rounded value is ";
    RoundToTens(number);
    cout << number << endl;

    // Вывод задания 4
    int a = 5;
    int b = 4;
    cout << "Address of a: " << &a << endl;
    cout << "Address of b: " << &b << endl;

    double c = 13.5;
    cout << "Address of c: " << &c << endl;
    bool d = true;
    cout << "Address of d: " << &d << endl;

    // Вывод задания 4
    int arraya[10] = { 1, 2, 7, -1, 5, 3, -1, 1, 6 };
    cout << "Size of int type: " << sizeof(int) << endl;
    for (int i = 0; i < 10; i++)
    {
        cout << "Address of a[" << i << "]: " << &arraya[i] << endl;
    }
    cout << endl;
    cout << "Size of int type: " << sizeof(double) << endl;
    double arrayb[10] = { 1.0, 2.0, 7.0, -1.0, 5.0, 3.5, -1.8, 7.2, 1.9, 6.2 };
    for (int i = 0; i < 10; i++)
    {
        cout << "Address of b[" << i << "]: " << &arrayb[i] << endl;
    }

    // Вывод задания 4
    int a1 = 5;
    int& b1 = a1;
    cout << "Address of a: " << &a1 << endl;
    cout << "Address of b: " << &b1 << endl;

    cout << endl;
    b1 = 7;
    cout << "Value of a: " << a1 << endl;

    // Вывод задания 4 Это закоментить
    double a2 = 5.0;
    cout << "Address of a in main(): " << &a2 << endl;
    cout << "Value of a in main(): " << a2 << endl;
    cout << endl;

    Foo(a2);

    cout << endl;
    cout << "Value of a in main(): " << a2 << endl;

    // Вывод задания 4 Раскоментить

    //double a2 = 5.0;
    //cout << "Address of a in main(): " << &a2 << endl;
    //cout << "Value of a in main(): " << a2 << endl;
    //cout << endl;
    
   // Foo(a2);
    
    //cout << endl;
    //cout << "Value of a in main(): " << a2 << endl;

    // Вывод задания 4
    int a3 = 5;
    int* pointer = &a3;
    
    cout << "Address of a: " << &a3 << endl;
    cout << "Address in pointer: " << pointer << endl;
    cout << "Address of pointer: " << &pointer << endl;
    
    cout << endl;
    * pointer = 7;
    cout << "Value in a: " << a3 << endl;
    cout << "Value by pointer address: " << *pointer << endl;

    return 0;
}