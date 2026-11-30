Project_C — Квітковий магазин

Проєкт з дисципліни «Об’єктно-орієнтоване програмування».

Частина B — успадкування, абстрактні класи, поліморфізм.
Частина C — делегати і події.

Виконала: Велигодська А.С., група 621п, ХАІ, 2026.

Предметна область

Квітковий магазин приймає на склад квіти, складає з них букети і продає їх клієнтам з доставкою. Магазин має склад квітів, працівників (флористи, кур’єри, менеджер), зареєстрованих клієнтів і замовлення. Клієнт обирає букет, магазин створює замовлення, призначає флориста, клієнт оплачує замовлення (можна частково бонусними балами) і отримує нові бонусні бали; після складання букета замовлення виконується, або його можна скасувати.

Структура рішення
Проєкт	Вміст
Project_C	консольний застосунок .NET 10: класи, інтерфейси і переліки предметної області, кожен в окремому файлі *.cs; меню програми в Program.cs
Project_C.Tests	проєкт модульних тестів MSTest: 7 тест-класів, 90 тест-методів, 108 тестових випадків
Абстрактні класи: Product, Person
Класи: FlowerShop, Flower, Bouquet, BouquetItem, Order, Customer, Employee
Власні інтерфейси: IPerson, IPriceable, IPrintable
Інтерфейси .NET: IComparable<T>, ICloneable, IEnumerable<T>
Власні делегати: StockChangedHandler, OrderStatusChangedHandler
Переліки: FlowerType, FlowerColor, WrappingType, OrderStatus, EmployeePosition
Частина B: успадкування, абстрактні класи, поліморфізм
Ієрархії класів
Абстрактний клас	Абстрактні члени	Віртуальні методи	Нащадки
Product : IPriceable, IPrintable, IComparable<Product>	властивості Title, Category; метод GetPrice()	PrintToDisplay()	Flower, Bouquet
Person : IPerson, IPrintable, IComparable<Person>	властивість Role; метод CanEarnBonus()	PrintToDisplay()	Customer, Employee
Інтерфейси .NET і множинна реалізація інтерфейсів
Клас	Інтерфейси	Для чого
Product (Flower, Bouquet)	IPriceable, IPrintable, IComparable<Product>	сортування складу за ціною
Bouquet	+ ICloneable, IEnumerable<BouquetItem>	копія букета; перебір позицій у foreach
Person (Customer, Employee)	IPerson, IPrintable, IComparable<Person>	сортування людей за ім’ям
Order	IPrintable, IComparable<Order>	сортування замовлень за датою доставки
Поліморфізм
Перевизначення віртуального методу: PrintToDisplay() оголошено virtual у Product і Person, похідні класи перевизначають його (override) і викликають base.PrintToDisplay(). У списку List<Product> / List<Person> під час виконання викликається реалізація фактичного типу об’єкта.
Змінні типу інтерфейс: List<IPriceable>, List<IPrintable>, List<IPerson> містять об’єкти різних класів; виклик GetPrice(), PrintToDisplay(), GetContactInfo() виконує реалізацію конкретного класу.

Демонстрація — пункт меню 6. Демонстрація поліморфізму.

Частина C: делегати і події
Делегати
Делегат	Вид	Використання
StockChangedHandler(Flower flower, string action)	власний	тип події FlowerShop.StockChanged; змінна делегата з кількома методами (+=, -=)
OrderStatusChangedHandler(Order order, OrderStatus oldStatus, OrderStatus newStatus)	власний	тип події Order.StatusChanged
Predicate<Flower>	.NET	FindFlowers(condition), ForEachFlower(condition, …), пошук квітів за умовою
Action<Flower>	.NET	ForEachFlower(…, action) — знижка на всі квіти одного виду
Func<Order, bool>	.NET	GetOrdersSum(filter) — виторг і сума неоплачених замовлень
EventHandler<Order>	.NET	тип події FlowerShop.OrderCreated
Події
Подія	Коли генерується	Обробники
FlowerShop.StockChanged	прийняття квітки, списання несвіжих, групова знижка	журнал подій + кольорове сповіщення (можна відписати / підписати)
FlowerShop.OrderCreated	створення замовлення	журнал + сповіщення; підписує замовлення на StatusChanged
Order.StatusChanged	оплата, виконання, скасування	журнал + сповіщення

Нові пункти меню: 1.6 пошук квітів за умовою, 1.7 знижка на всі квіти виду, 7. Події та делегати (журнал подій, вимкнення / увімкнення сповіщень, очищення журналу, демонстрація делегатів).

Меню програми
1. Склад квітів     – показати (за ціною), прийняти квітку, знайти за видом, знижка, списати несвіжі,
                      пошук за умовою, знижка на всі квіти виду
2. Букети           – показати, скласти новий, додати квіти, прибрати квітку, зробити копію
3. Клієнти          – показати (за алфавітом), зареєструвати, знайти за телефоном
4. Працівники       – показати, найняти, звільнити, підвищити зарплату
5. Замовлення       – показати (за датою), оформити, призначити флориста, оплатити (з бонусами),
                      виконати, скасувати, фільтр за статусом, виторг
6. Демонстрація поліморфізму
7. Події та делегати – журнал подій, сповіщення (підписка / відписка), демонстрація делегатів
0. Вихід

Некоректне введення (літери замість чисел, неіснуючий пункт, неправильна дата) обробляється повторним запитом, помилки предметної області (повторний телефон, ліміт 101 квітка, заборонений перехід статусу тощо) — повідомленням «Помилка: …».

Відношення між класами
Класи	Відношення
Flower, Bouquet → Product; Customer, Employee → Person	успадкування (генералізація)
FlowerShop → Order	композиція: замовлення створює тільки магазин (метод CreateOrder)
Bouquet → BouquetItem	композиція: позиції створює сам букет (метод AddFlower)
FlowerShop → Flower, Employee, Customer	агрегація: у магазин передаються готові об’єкти
Order → Bouquet	агрегація: готовий букет передається в конструктор Order
Order → Customer, Employee (Florist); BouquetItem → Flower	асоціація
Product, Person, Order, Bouquet → інтерфейси	реалізація
Діаграма класів

Діаграма класів

Unit-тести

Усі методи реалізовано, усі 108 тестових випадків проходять.

Тест-клас	Тест-методів	Тестових випадків
FlowerTests	7	15
BouquetTests	15	20
PersonTests	9	13
OrderTests	13	13
FlowerShopTests	18	18
PolymorphismTests (частина B)	16	17
DelegatesEventsTests (частина C)	12	12
Разом	90	108
Функціональне тестування

Відеозапис тестування програми: Google Drive

Запуск

Visual Studio 2026: відкрити Project_C.slnx.

програма: зробити Project_C запускним проєктом, Ctrl+F5;
тести: Тест → Виконати всі тести.
