#include <iostream>
#include <algorithm>
#include <cstdlib>
#include <ctime>
using namespace std;

// Функция сортировки
void sortArray(double* arr, int size) {
    sort(arr, arr + size);
}

// Функция поиска индекса элемента
int findIndex(int* arr, int size, int value) {
    for (int i = 0; i < size; ++i) {
        if (arr[i] == value) return i;
    }
    return -1;
}

// Функция подсчета строчных букв
int countLetters(char* arr, int size) {
    int count = 0;
    for (int i = 0; i < size; ++i) {
        if (arr[i] >= 'a' && arr[i] <= 'z') count++;
    }
    return count;
}

// Функция создания массива со случайными числами
int* MakeRandomArray(int arraySize) {
    int* arr = new int[arraySize];
    for (int i = 0; i < arraySize; ++i) {
        arr[i] = rand() % 101;
    }
    return arr;
}

int main()
{
    // Выделяем память под массив вещественных чисел и инициализируем его
    double* doubleArray = new double[10] {1.0, 15.0, -8.2, -3.5, 12.6, 38.4, -0.5, 4.5, 16.7, 4.5};

    cout << "Array of double:" << endl;
    for (int i = 0; i < 10; ++i) {
        cout << doubleArray[i] << " ";
    }
    cout << endl;

    delete[] doubleArray;

    // Выделяем память под массив булевых чисел
    bool* boolArray = new bool[6] {true, false, true, true, false, false};

    cout << "Array of bool:" << endl;
    for (int i = 0; i < 6; ++i) {
        cout << (boolArray[i] ? "true" : "false") << " ";
    }
    cout << endl;

    // Освобождаем память
    delete[] boolArray;

    int n;
    cout << "Enter char array size: ";
    cin >> n;

    // Выделяем память под массив символов размера n
    char* charArray = new char[n];

    // Запрашиваем ввод каждого символа
    for (int i = 0; i < n; ++i) {
        cout << "Enter a[" << i << "]: ";
        cin >> charArray[i];
    }

    cout << "Your char array is:" << endl;
    for (int i = 0; i < n; ++i) {
        cout << charArray[i] << " ";
    }
    cout << endl;

    delete[] charArray;


    const int size = 10;
    double* arr = new double[size] {1.0, 15.0, -8.2, -3.5, 12.6, 38.4, -0.5, 4.5, 16.7, 4.5};

    cout << "Array of double:" << endl;
    for (int i = 0; i < size; ++i) cout << arr[i] << " ";
    cout << "\n\n";

    sortArray(arr, size);

    cout << "Sorted array of double:" << endl;
    for (int i = 0; i < size; ++i) cout << arr[i] << " ";
    cout << endl;

    delete[] arr;

    const int size2 = 10;
    int* array = new int[size2] {1, 15, -8, -3, 12, 38, 0, 4, 16, 4};

    cout << "Int array:" << endl;
    for (int i = 0; i < size2; ++i) cout << array[i] << " ";
    cout << "\n\n";

    int searchValue = 12;
    cout << "Enter searching value: " << searchValue << endl;
    int index = findIndex(array, size, searchValue);

    if (index != -1) {
        cout << "Index of searching value " << searchValue << " is: " << index << endl;
    }
    else {
        cout << "Value not found." << endl;
    }

    delete[] array;

    const int sizenew = 15;
    char* charArray2 = new char[sizenew] {'a', '5', 'm', 'i', '%', '!', 's', 'p', '*', '9', 'f', '^', ';', 'q', 'k'};

    cout << "Char array is:" << endl;
    for (int i = 0; i < sizenew; ++i) cout << charArray2[i] << " ";
    cout << "\n\n";

    int lettersCount = countLetters(charArray2, size);
    cout << "Letters in array: " << lettersCount << endl;

    delete[] charArray2;

    srand(time(0)); // Инициализация генератора случайных чисел

    // Создаем и выводим массив из 5 элементов
    int* array1 = MakeRandomArray(5);
    cout << "Random array of 5:" << endl;
    for (int i = 0; i < 5; ++i) cout << array1[i] << " ";
    cout << "\n\n";
    delete[] array1;

    // Создаем и выводим массив из 8 элементов
    int* array2 = MakeRandomArray(8);
    cout << "Random array of 8:" << endl;
    for (int i = 0; i < 8; ++i) cout << array2[i] << " ";
    cout << "\n\n";
    delete[] array2;

    // Создаем и выводим массив из 13 элементов
    int* array3 = MakeRandomArray(13);
    cout << "Random array of 13:" << endl;
    for (int i = 0; i < 13; ++i) cout << array3[i] << " ";
    cout << "\n\n";
    delete[] array3;


    return 0;
}