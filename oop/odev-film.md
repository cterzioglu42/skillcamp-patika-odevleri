# Online Film Satış ve Kiralama

```mermaid
classDiagram
  class Uygulama {
    +filmleriListele()
    +filmleriSirala(String olcut)
    +aboneOl(Kullanici k) Abone
  }
  class Film {
    -String ad
    -double satisFiyati
    -int kiraKredisi
    -boolean mevcut
  }
  class Kullanici {
    -String ad
    -String eposta
    +satinAl(Film f)
    +talepEt(Film f)
  }
  class Abone {
    -int kredi
    +krediSatinAl(int miktar)
    +kirala(Film f)
  }
  class Siparis {
    -DateTime tarih
  }
  class Satis
  class Kiralama
  class FilmTalebi
  Uygulama "1" o-- "0..*" Film
  Uygulama "1" o-- "0..*" Kullanici
  Kullanici <|-- Abone
  Kullanici "1" --> "0..*" Siparis
  Siparis <|-- Satis
  Siparis <|-- Kiralama
  Siparis "0..*" --> "1" Film
  Kullanici "1" --> "0..*" FilmTalebi
  FilmTalebi --> Film
```

Kiralama yalnızca abonelere açıktır ve kredi bakiyesinden düşülür; satın alma her kullanıcıya açıktır.
