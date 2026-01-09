int borrowedBookCount = 2;
bool isBookBorrowed = false;

if (isBookBorrowed)
{
    Console.WriteLine("Kitap şu an ödünç verilmiş.");
}
else if (borrowedBookCount >= 3)
{
    Console.WriteLine("Öğrenci daha fazla kitap alamaz.");
}
else
{
    Console.WriteLine("Kitap başarıyla ödünç verildi.");
}