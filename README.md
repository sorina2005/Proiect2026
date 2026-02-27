# Proiect2026 - Aplicatie pentru Testarea Cunostintelor Generale

## Descriere Proiect
**Proiect2026** este o aplicatie desktop dezvoltata in limbajul **C#** utilizand framework-ul **Windows Forms**. Scopul principal al software-ului este evaluarea cunostintelor generale ale utilizatorilor printr-un sistem de chestionare interactiv. Aplicatia permite gestionarea intrebarilor, monitorizarea progresului in timp real si salvarea scorurilor intr-un clasament global.

## Functionalitati Principale
* **Sistem de Autentificare:** Modul dedicat pentru identificarea utilizatorilor si gestionarea sesiunilor de joc.
* **Motor de Evaluare:** Generarea dinamica a intrebarilor dintr-o baza de date externa, cu functii de amestecare (shuffling) pentru a asigura diversitatea.
* **Modul de Administrare:** Interfata securizata pentru incarcarea datelor din fisiere text si exportul acestora in format binar.
* **Sistem de Clasament:** Vizualizarea celor mai bune 10 performante, sortate algoritmic prin tehnologii LINQ.
* **Persistenta Datelor:** Stocarea informatiilor despre scoruri in fisiere plane (`.txt`) si a bazei de intrebari prin serializare binara.

## Arhitectura Tehnica si Concepte Programare
Proiectul a fost structurat pentru a respecta bunele practici de inginerie software, utilizand urmatoarele concepte:

### 1. Programare Orientata pe Obiecte (POO)
* **Abstractizare si Mostenire:** Utilizarea clasei abstracte `intrebare` ca fundament pentru diverse tipuri de itemi de evaluare.
* **Polimorfism:** Implementarea metodei `verificarespuns` prin suprascriere (override), permitand un comportament specific pentru clasa `intrebaregrila`.
* **Interfete:** Utilizarea interfetei `ievaluabil` pentru a contracta comportamentul de validare a raspunsurilor.

### 2. Gestiunea Datelor
* **Colectii Generice:** Utilizarea `List<T>` pentru manipularea dinamica a obiectelor in memorie.
* **LINQ (Language Integrated Query):** Aplicarea expresiilor Lambda pentru sortarea si filtrarea datelor in modulul de clasament.
* **Serializare:** Implementarea clasei `BinaryFormatter` pentru salvarea starii obiectelor intr-un format eficient.

### 3. Controlul Fluxului si Exceptii
* **Custom Exceptions:** Definirea clasei `quizexception` pentru tratarea situatiilor de eroare specifice logicii de business a aplicatiei.
* **Validari de Input:** Verificarea integritatii datelor introduse de utilizator in formularele de login si administrare.

## Instructiuni de Rulare
1. Asigurati-va ca aveti instalat **.NET Framework** sau Visual Studio.
2. Clonati depozitul (repository).
3. Deschideti fisierul `Proiect2026.sln` si executati comanda **Build & Run**.
