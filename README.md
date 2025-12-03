# Część II. Aplikacja Mobilna
### Wygląd:
 -  Wymiary okna muszą być stałe 800x500 px
 -  W pasku tytułowym programu umieść swoje imię (na belce)
 -  Tytuł programu: Felgi
 -  Wstaw obraz f0.jpg
 -  Etykieta z informacja o numerze felgi, numer jest o 1 większy od numeru w grafice
 -  Dwa przyciski: Poprzednia i Następna
 -  Etykieta: Wybierz felgę
 -  Pole do wprowadzenia danych z placeholderem: podaj numer felgi (1-10)
 -  Przycisk z napisem: Wylosuj dla mnie felgę
### Format:
 -  Tło AntiqueWhite
 -  Etykieta z numerem felgi wielkość czcionki 50, na środku
 -  Przyciski: Poprzedni, następny:
 -  Szerokość 150,
 -  Tło SaddleBrown
 -  Pierwszy wyrównany do lewej, drugi do prawej
 -  Szerokość pola edycyjnego 200, na środku, kolor placeholdera czarny
 -  Przycisk losowania na środku, szerokość 300, tło SaddleBrown

### Działanie aplikacji:
 -  Po kliknięciu przycisków Następna i Poprzednia powinna zmieniać się grafika oraz
etykieta z numerem
 -  Po grafice z nr 9 następna jest z numerem 0, po grafice z numerem 0 poprzednią jest
z 9 (zawijanie)
 -  Po wpisaniu liczby i zatwierdzeniu enterem ma się pojawić grafika i zaktualizować
etykieta, w przypadku wprowadzenia błędnej wartości ma być ignorowana (brak
akcji)
 -  Po kliknięciu przycisku ma być wylosowana liczba z przedziału [0,9] i ustawiona
grafika wraz z etykietą