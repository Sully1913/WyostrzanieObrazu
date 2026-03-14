/*
 * Temat projektu:   Wyostrzanie obrazu
 * Opis:             Klasa zawierająca implementację algorytmu wyostrzania
 *
 * Autor:            Konrad Salej
 * Semestr/Rok:      Semestr 5, Rok akademicki 2025/2026
 * Wersja:           v1.0
 * Historia zmian:   v1.0 - Wydzielenie logiki z Form1.cs
 */

using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace JaProj
{
    internal class ImageSharpening
    {
        // Import biblioteki ASM
        [DllImport("JAAsm.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void MyProc1(IntPtr ptrSrc, IntPtr ptrDst, int stride, int startRow, int endRow, int widthBytes);

        /*
         * Nazwa metody:     ProcessImage
         * Opis:             Zarządza podziałem pracy na wątki i wyborem biblioteki.
         * Parametry wejściowe:
         * ptrSrc - Wskaźnik do początku danych obrazu źródłowego
         * ptrDst - Wskaźnik do początku danych obrazu wynikowego
         * stride - Szerokość wiersza w bajtach (z paddingiem)
         * height - Wysokość obrazu w pikselach
         * widthBytes - Szerokość użyteczna danych (width * 3)
         * threadsCount - Liczba wątków do uruchomienia (1-64)
         * useAsm - Flaga wyboru biblioteki (true = ASM, false = C#)
         */
        public void ProcessImage(IntPtr ptrSrc, IntPtr ptrDst, int stride, int height, int widthBytes, int threadsCount, bool useAsm)
        {
            int range = height - 2; // Omijamy krawędzie (górną i dolną)

            // uruchomienie pętli równoległej
            Parallel.For(0, threadsCount, new ParallelOptions { MaxDegreeOfParallelism = threadsCount }, i =>
            {
                // dekompozycja domeny - podział wierszy na wątki
                int start = 1 + (range * i) / threadsCount;
                int end = 1 + (range * (i + 1)) / threadsCount;

                if (useAsm)
                {
                    // wywołanie procedury Asemblerowej
                    MyProc1(ptrSrc, ptrDst, stride, start, end, widthBytes);
                }
                else
                {
                    // wywołanie metody C#
                    ProcessCsharp(ptrSrc, ptrDst, stride, start, end, widthBytes);
                }
            });
        }

        /*
         * Nazwa metody:     ProcessCsharp
         * Opis:             Implementacja wyostrzania obrazu w C#.
         */
        private unsafe void ProcessCsharp(IntPtr ptrSrc, IntPtr ptrDst, int stride, int startRow, int endRow, int widthBytes)
        {
            byte* src = (byte*)ptrSrc.ToPointer();
            byte* dst = (byte*)ptrDst.ToPointer();

            for (int y = startRow; y < endRow; y++)
            {
                // wskaźniki pomocnicze do wierszy
                byte* pUp = src + (y - 1) * stride;
                byte* pCurr = src + y * stride;
                byte* pDown = src + (y + 1) * stride;
                byte* pOut = dst + y * stride;

                // pętla po pikselach (z pominięciem marginesów bocznych)
                for (int x = 3; x < widthBytes - 3; x++)
                {
                    int center = pCurr[x];
                    int up = pUp[x];
                    int down = pDown[x];
                    int left = pCurr[x - 3];
                    int right = pCurr[x + 3];

                    // wzór filtru: 5*srodek - (gora + dol + lewo + gora)
                    int val = (5 * center) - (up + down + left + right);

                    // saturacja wyniku do zakresu [0, 255]
                    if (val > 255) val = 255;
                    else if (val < 0) val = 0;

                    pOut[x] = (byte)val;
                }
            }
        }
    
    }
}
