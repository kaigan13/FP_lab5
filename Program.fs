// Функция, которая принимает два числа и возвращает их сумму.
let add x y = x + y

// Функция, которая принимает два числа и возвращает их разность.
let subtract x y = x - y

// Функция, которая принимает два числа и возвращает их произведение.
let multiply x y = x * y

// Функция, которая принимает два числа и возвращает результат деления.
// Используем float, чтобы избежать целочисленного деления
let divide x y = 
    if y = 0.0 then 
        failwith "Деление на ноль невозможно"
    else 
        x / y




// Рекурсивная функция для вычисления факториала числа.


// Используем хвостовую рекурсию для эффективности
let rec factorial n =
    let rec loop acc n =
        if n <= 1 then acc
        else loop (acc * n) (n - 1)
    loop 1 n



// Создаем специализированные функции из общей
let addFive = add 5    // теперь addFive y = 5 + y
let multiplyByTen = multiply 10 // частично применяем функцию multiply





// ТЕСТЫ


[<EntryPoint>]
let main argv =
    printfn "Сумма: 3 + 4 = %d" (add 3 4)
    printfn "Разность: 10 - 6 = %d" (subtract 10 6)
    printfn "Произведение: 5 * 8 = %d" (multiply 5 8)
    printfn "Деление: 20 / 4 = %f" (divide 20.0 4.0)
    printfn "Факториал: 5! = %d" (factorial 5)

    printfn "Спец функции из общих:"
    printfn "5 + 10 = %d" (addFive 10)
    printfn "10 * 3 = %d" (multiplyByTen 3)

    0 // возвращаем целое число как код завершения

