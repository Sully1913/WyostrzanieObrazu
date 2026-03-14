; ==============================================================================
; Temat projektu:   Wyostrzanie obrazu
; Opis algorytmu:   Algorytm splotu wykorzystujacy maske 3x3 do wyostrzania obrazu.
;                   Dla kazdego piksela obliczana jest nowa wartosc na podstawie
;                   sasiadow.
;
; Autor:            Konrad Salej
; Semestr/Rok:      Semestr 5, Rok akademicki 2025/2026
; Wersja:           v2.5 - Wersja finalna
; Historia zmian:   v1.0   - Implementacja szkieletu
;                   v1.5 - Dodanie obslugi petli
;                   v2.0 - Optymalizacja wektorowa i saturacja
;                   v2.5 - Finalne poprawki
; ==============================================================================

.code

; ==============================================================================
; Nazwa procedury:  MyProc1
; Opis:             Glowna procedura przetwarzajaca obraz w Asemblerze x64.
;                   Wykonuje splot (filtr wyostrzajacy) na fragmencie obrazu.
;
; Parametry wejsciowe:
;   RCX - Wskaznik do bufora zrodlowego (ptrSrc)
;   RDX - Wskaznik do bufora docelowego (ptrDst)
;   R8  - Stride (szerokosc wiersza w bajtach z wyrownaniem)
;   R9  - Wiersz startowy (startRow)
;   [RSP+40] - Wiersz koncowy (endRow) - przekazywany przez stos
;   [RSP+48] - Szerokosc obrazu w bajtach (widthBytes) - przekazywany przez stos
;
;   Rejestry modyfikowane: RAX, R10, R11, XMM0-XMM5
;   Rejestry zachowywane: RBX, RSI, RDI, R12-R15
; ==============================================================================

PUBLIC MyProc1

MyProc1 PROC
    push rbx                 ; odlozenie rejestru RBX na stos
    push rsi                 ; odlozenie rejestru RSI na stos 
    push rdi                 ; odlozenie rejestru RDI na stos
    push r12                 ; odlozenie rejestru R12 na stos
    push r13                 ; odlozenie rejestru R13 na stos
    push r14                 ; odlozenie rejestru R14 na stos
    push r15                 ; odlozenie rejestru R15 na stos

    mov r10, [rsp + 96]      ; pobranie parametru endRow do rejestru R10
    mov r11, [rsp + 104]     ; pobranie parametru widthBytes do rejestru R11

    cmp r9, r10              ; Porownanie wiersza startowego z koncowym
    jge EndProc              ; Jesli start >= koniec, skocz do wyjscia

RowLoop:                     ; glowna petla
    cmp r9, r10              ; sprawdzenie czy osiagnieto ostatni wiersz
    jge EndProc              ; jesli tak, zakoncz przetwarzanie

    mov rax, r9              ; skopiowanie numeru biezacego wiersza do rax  
    imul rax, r8             ; mnozymy numer wiersza * szerokosc wiersza, wiemy ile bajtow pominac od startu

    mov rbx, rcx             ; rbx = adres poczatku obrazu zrodlowego
    add rbx, rax             ; dodajemy do adresu poczatku obrazu offset do biezacego wiersza
    mov rsi, rbx             ; kopiujemy adres biezacego wiersza do RSI
    sub rsi, r8              ; odejmujemy szerokosc jednego wiersza
    mov rdi, rbx             ; kopiujemy adres biezacego wiersza do RDI
    add rdi, r8              ; dodajemy szerokosc jednego wiersza
    mov r12, rdx             ; r12 = Adres poczatkowy pustego obrazu wynikowego
    add r12, rax             ; dodajemy adres poczatku obrazu
    mov rax, 3               ; rax = 3 pomijamy pierwszy pixel ktory nie ma sasiada z lewej

ColLoop:
    mov r13, r11             ; wczytujemy szerokosc obrazu do r13
    sub r13, 17              ; odejmujemy
    cmp rax, r13             ; porownujemy aktualny indeks z granica do ktorej mozemy uzyc wektorow
    jg  ScalarFallback       ; jesli rax > 13, przejdz do wersji skalarnnej

    movdqu xmm0, xmmword ptr [rbx + rax]        ; wczytanie 16 bajtow (16 pikseli) z obrazu zrodlowego
    pmovzxbw xmm1, xmm0                         ; rozeszerzenie dolnych 8 bajtow do wordow
    pshufd xmm0, xmm0, 0EEh                     ; przemieszczenie gornych 8 bajtow na dol
    pmovzxbw xmm2, xmm0                         ; rozeszerzenie gornych 8 bajtow do wordow

    movdqa xmm3, xmm1                           ; kopiujemy dolne 8 wordow do xmm3
    movdqa xmm4, xmm2                           ; kopiujemy gorne 8 wordow do xmm4
    psllw xmm3, 2                               ;  mnozymy kazdy z 8 dolnych word przez 4
    psllw xmm4, 2                               ; mnozymy kazdy z 8 gornych word przez 4
    paddw xmm1, xmm3                            ; dodajemy do kazdego z 8 dolnych wordow jego 4-krotnosc
    paddw xmm2, xmm4                            ; dodajemy do kazdego z 8 gornych wordow jego 4-krotnosc

    movdqu xmm5, xmmword ptr [rsi + rax]        ; wczytanie 16 bajtow (16 pikseli) z gornego sasiada
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie dolnych 8 bajtow do wordow
    psubw xmm1, xmm0                            ; odejmujemy od dolnych 8 wordow wartosci gornego sasiada
    pshufd xmm5, xmm5, 0EEh                     ; przemieszczenie gornych 8 bajtow do dolnej czesci rejestru
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie gornych 8 bajtow do wordow
    psubw xmm2, xmm0                            ; odejmujemy od gornych 8 wordow wartosci gornego sasiada

    movdqu xmm5, xmmword ptr [rdi + rax]        ; wczytanie 16 bajtow (16 pikseli) z dolnego sasiada
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie dolnych 8 bajtow do wordow
    psubw xmm1, xmm0                            ; odejmujemy od dolnych 8 wordow wartosci dolnego sasiada
    pshufd xmm5, xmm5, 0EEh                     ; przemieszczenie gornych 8 bajtow do dolnej czesci rejestru
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie gornych 8 bajtow do wordow
    psubw xmm2, xmm0                            ; odejmujemy od gornych 8 wordow wartosci dolnego sasiada

    movdqu xmm5, xmmword ptr [rbx + rax - 3]    ; wczytanie 16 bajtow (16 pikseli) z lewego sasiada
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie dolnych 8 bajtow do wordow
    psubw xmm1, xmm0                            ; odejmujemy od dolnych 8 wordow wartosci lewego sasiada
    pshufd xmm5, xmm5, 0EEh                     ; przemieszczenie gornych 8 bajtow do dolnej czesci rejestru
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie gornych 8 bajtow do wordow
    psubw xmm2, xmm0                            ; odejmujemy od gornych 8 wordow wartosci lewego sasiada

    movdqu xmm5, xmmword ptr [rbx + rax + 3]    ; wczytanie 16 bajtow (16 pikseli) z prawego sasiada
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie dolnych 8 bajtow do wordow
    psubw xmm1, xmm0                            ; odejmujemy od dolnych 8 wordow wartosci prawego sasiada
    pshufd xmm5, xmm5, 0EEh                     ; przemieszczenie gornych 8 bajtow do dolnej czesci rejestru
    pmovzxbw xmm0, xmm5                         ; rozeszerzenie gornych 8 bajtow do wordow
    psubw xmm2, xmm0                            ; odejmujemy od gornych 8 wordow wartosci prawego sasiada
                                    
    packuswb xmm1, xmm2                         ; spakowanie dolnych i gornych 8 wordow do bajtow
    movdqu xmmword ptr [r12 + rax], xmm1        ; zapisanie 16 przetworzonych pikseli do obrazu wynikowego

    add rax, 16                                 ; przesuniecie o 16 bajtow do przodu (nastepne 16 pikseli)
    jmp ColLoop                                 ; powrot do poczatku petli

ScalarFallback: 
    mov r13, r11                                ; kopiujemy szerokosc obrazu do r13
    sub r13, 1                                  ; zmiejnszenie r13 o 1 aby uzyskac ostatni pixel do przetworzenia w wierszu
    cmp rax, r13                                ; porownanie aktualnego indeksu kolumny z koncem wiersza
    jge NextRow                                 ; jesli rax >= r13, przejdz do nastepnego wiersza

    movzx r14d, byte ptr [rbx + rax]            ; wczytanie wartosci piksela srodkowego i rozszerzenie do 32 bitow
    imul r14d, 5                                ; pommnozenie wartosci piksela srodkowego przez 5

    movzx r15d, byte ptr [rsi + rax]            ; wczytanie wartosci piksela gornego sasiada
    sub r14d, r15d                              ; odjecie wartosci piksela gornego sasiada
    movzx r15d, byte ptr [rdi + rax]            ; wczytanie wartosci piksela dolnego sasiada
    sub r14d, r15d                              ; odjecie wartosci piksela dolnego sasiada
    movzx r15d, byte ptr [rbx + rax - 3]        ; wczytanie wartosci piksela lewego sasiada
    sub r14d, r15d                              ; odjecie wartosci piksela lewego sasiada
    movzx r15d, byte ptr [rbx + rax + 3]        ; wczytanie wartosci piksela prawego sasiada
    sub r14d, r15d                              ; odjecie wartosci piksela prawego sasiada

    cmp r14d, 0                                 ; sprawdzenie czy wyliczona wartosc jest mniejsza od 0
    jge CheckMax                                ; jesli >=0 , przejdz do sprawdzenia gornej granicy
    xor r14d, r14d                              ; jesli < 0, ustaw wartosc na 0 (clamp do minimum)
    jmp Store                                   ; przejdz do zapisu wyniku
CheckMax:
    cmp r14d, 255                               ; czy wynik przekracza 255
    jle Store                                   ; jesli wynik <= 255, przejdz do zapisu
    mov r14d, 255                               ; jesli wynik > 255, ustaw na 255 (clamp do maksimum)
Store:                                      
    mov byte ptr [r12 + rax], r14b              ; zapisanie koncowej wartosci piksela do obrazu wynikowego
    
    inc rax                                     ; przejdz do nastepnego piksela w wierszu
    jmp ScalarFallback                          ; powrot do wersji skalarnej

NextRow:
    inc r9                                      ; przejscie do nastepnego wiersza
    jmp RowLoop                                 ; powrot do glownej petli wierszy

EndProc:
    pop r15                                     ; przywrocenie rejestru R15 ze stosu
    pop r14                                     ; przywrocenie rejestru R14 ze stosu
    pop r13                                     ; przywrocenie rejestru R13 ze stosu
    pop r12                                     ; przywrocenie rejestru R12 ze stosu
    pop rdi                                     ; przywrocenie rejestru RDI ze stosu
    pop rsi                                     ; przywrocenie rejestru RSI ze stosu
    pop rbx                                     ; przywrocenie rejestru RBX ze stosu
    ret
MyProc1 ENDP
END