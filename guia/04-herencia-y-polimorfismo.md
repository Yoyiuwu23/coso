# 🟡 Nivel 4: Herencia, Clases Abstractas y Polimorfismo

> **Objetivo:** Reutilizar código entre clases de RPG (Guerrero, Mago, Arquero, Enemigos) y lograr que el motor de combate trate a todos de forma uniforme sin llenar el código de `if/else`.

---

## 1. Herencia: Relación "es un"

En un RPG, un **Guerrero** *es un* **Personaje**, un **Mago** *es un* **Personaje** y un **Orco** también *es un* **Personaje**. Todos tienen `Nombre`, `Vida`, `AtaqueBase` y pueden recibir daño.

En lugar de copiar y pegar esas propiedades en cada clase, creamos una **[clase base](# "Clase padre que concentra los datos y comportamientos compartidos, como Personaje")** (`Personaje`) y **[clases derivadas](# "Clases hijas que heredan de la clase base y agregan o modifican comportamiento")** (`Guerrero`, `Mago`, `Arquero`).

```text
               ┌──────────────────────┐
               │ <<abstract>>         │
               │      Personaje       │
               └──────────┬───────────┘
         ┌────────────────┼────────────────┐
         ▼                ▼                ▼
   ┌──────────┐     ┌──────────┐     ┌──────────┐
   │ Guerrero │     │   Mago   │     │ Arquero  │
   └──────────┘     └──────────┘     └──────────┘
```

---

## 2. Clases Abstractas (`abstract`), `virtual`, `override` y `base`

- **[`abstract class`](# "Clase incompleta que sirve de molde base; no puedes hacer new Personaje() directamente")**: No se puede instanciar directamente (`new Personaje()` da error). Sirve como molde base para clases concretas.
- **[`abstract` método](# "Método sin cuerpo que obliga a cada clase hija a escribir su propia implementación con override")**: Obliga a todas las clases hijas a implementar su propia versión.
- **[`virtual` método](# "Método con código por defecto que las subclases pueden sobrescribir opcionalmente con override")**: Tiene una implementación por defecto, pero las hijas *pueden* modificarla con `override`.
- **[`base`](# "Palabra clave para invocar el constructor o un método de la clase padre")**: Llama al constructor o a un método de la clase padre.

```csharp
public abstract class Personaje
{
    public string Nombre { get; }
    // "protected set": la clase padre y sus clases hijas pueden cambiarlo, pero nadie desde afuera
    public int VidaMaxima { get; protected set; }
    public int Vida { get; protected set; }
    public int AtaqueBase { get; protected set; }
    public bool EstaVivo => Vida > 0;

    // Constructor protected: solo las clases hijas (como Guerrero o Mago) pueden invocarlo con "base(...)"
    protected Personaje(string nombre, int vidaMaxima, int ataqueBase)
    {
        Nombre = nombre;
        VidaMaxima = vidaMaxima;
        Vida = vidaMaxima;
        AtaqueBase = ataqueBase;
    }

    // "virtual": ofrece una forma estándar de recibir daño, pero las hijas pueden cambiarla con "override"
    public virtual void RecibirDanio(int danio)
    {
        int danioFinal = Math.Max(1, danio); // Todo golpe causa al menos 1 de daño
        Vida = Math.Max(0, Vida - danioFinal);
        Console.WriteLine($"  {Nombre} recibe {danioFinal} de daño (HP: {Vida}/{VidaMaxima}).");
    }

    // "abstract": no tiene cuerpo {}; OBLIGA a cada subclase a programar su propia habilidad
    public abstract void UsarHabilidadEspecial(Personaje objetivo);

    // "virtual": ataque básico compartido por todos los personajes
    public virtual void Atacar(Personaje objetivo)
    {
        Console.WriteLine($"{Nombre} realiza un ataque básico contra {objetivo.Nombre}.");
        objetivo.RecibirDanio(AtaqueBase); // Llama al RecibirDanio real del objetivo (polimorfismo)
    }
}
```

**¿Qué hace esta clase base?** Centraliza todo lo común (`Nombre`, `Vida`, `Atacar`, `RecibirDanio`) para no repetirlo en cada héroe, y deja un hueco obligatorio (`UsarHabilidadEspecial`) que cada clase hija debe rellenar a su manera.

### Creando clases derivadas con comportamientos únicos

```csharp
// "Guerrero : Personaje" significa que Guerrero hereda propiedades y métodos de Personaje
public class Guerrero : Personaje
{
    public int Armadura { get; private set; }

    // ": base(...)" envía los valores iniciales al constructor de la clase padre (Personaje)
    public Guerrero(string nombre)
        : base(nombre, vidaMaxima: 130, ataqueBase: 16)
    {
        Armadura = 5;
    }

    // "override": reemplaza RecibirDanio para restar primero la Armadura al golpe recibido
    public override void RecibirDanio(int danio)
    {
        int mitigado = Math.Max(1, danio - Armadura);
        Console.WriteLine($"  🛡️ La armadura de {Nombre} bloquea {Armadura} de daño.");
        base.RecibirDanio(mitigado); // Llama al RecibirDanio original del padre para descontar la Vida
    }

    // Implementación obligatoria del método abstracto del padre
    public override void UsarHabilidadEspecial(Personaje objetivo)
    {
        int danio = (int)(AtaqueBase * 1.8); // Golpe físico 80% más fuerte que un ataque básico
        Console.WriteLine($"⚔️ {Nombre} desata ¡GOLPE DEVASTADOR! contra {objetivo.Nombre}.");
        objetivo.RecibirDanio(danio);
    }
}

public class Mago : Personaje
{
    public int Mana { get; private set; } = 60; // Propiedad exclusiva del Mago

    public Mago(string nombre)
        : base(nombre, vidaMaxima: 85, ataqueBase: 10)
    {
    }

    public override void UsarHabilidadEspecial(Personaje objetivo)
    {
        const int costoMana = 20;
        if (Mana < costoMana) // Si no le alcanza el maná, recurre al ataque básico heredado
        {
            Console.WriteLine($"💨 {Nombre} no tiene suficiente maná y lanza un ataque básico.");
            Atacar(objetivo);
            return;
        }

        Mana -= costoMana; // Gasta 20 de maná
        int danioMagico = AtaqueBase * 3; // Triplica su ataque base en daño mágico
        Console.WriteLine($"🔥 {Nombre} conjura ¡BOLA DE FUEGO! (Maná restante: {Mana})");
        objetivo.RecibirDanio(danioMagico);
    }
}
```

**¿Qué hacen estas clases?**
- `Guerrero` aprovecha `base.RecibirDanio(...)` después de restar su `Armadura`, evitando duplicar el código que descuenta `Vida`.
- `Mago` añade `Mana` y hace que su `UsarHabilidadEspecial` consuma maná o haga `Atacar(objetivo)` si se quedó sin energía.

---

## 3. Polimorfismo en Acción

El **[polimorfismo](# "Tratar objetos de distintas subclases bajo un mismo tipo padre y que cada uno ejecute su propia versión de los métodos")** significa "muchas formas": puedes guardar un `Guerrero`, un `Mago` y un `Arquero` en una colección de tipo `Personaje` y llamar al mismo método. C# ejecutará en tiempo de ejecución la implementación real de cada objeto.

```csharp
// Guardamos objetos Guerrero y Mago dentro de una lista del tipo padre "Personaje"
List<Personaje> grupo = new()
{
    new Guerrero("Thorin"),
    new Mago("Elara")
};

Personaje jefe = new Guerrero("Caballero Oscuro");

// ¡Sin ningún if (personaje is Guerrero) ni switch!
foreach (Personaje heroe in grupo)
{
    // En la 1.ª vuelta ejecuta Guerrero.UsarHabilidadEspecial; en la 2.ª, Mago.UsarHabilidadEspecial.
    // Y dentro de ellas, jefe.RecibirDanio ejecuta la versión de Guerrero (con armadura).
    heroe.UsarHabilidadEspecial(jefe);
}
```

**¿Qué hace este bucle?** Tratar a todos como `Personaje` permite escribir un solo `foreach`, pero C# decide automáticamente en tiempo de ejecución el método exacto de cada clase real (`Thorin` lanza *Golpe Devastador* y `Elara` lanza *Bola de Fuego*).

Si mañana agregas una nueva clase `Paladin` o `Nigromante`, este bucle sigue funcionando **sin modificar una sola línea**.

---

## 4. La palabra clave `sealed`

Si quieres impedir que alguien herede de una clase concreta (o sobrescriba un método específico), usa [`sealed`](# "Cierra una clase o método para prohibir que otras subclases hereden o sobrescriban encima"):

```csharp
// "sealed" sella la clase: nadie podrá hacer "class MegaJefe : JefeFinal"
public sealed class JefeFinal : Personaje
{
    public JefeFinal() : base("Dragón Ancestral", 300, 28) { }

    public override void UsarHabilidadEspecial(Personaje objetivo)
    {
        Console.WriteLine($"🐉 {Nombre} escupe ¡ALIENTO DE FUEGO!");
        objetivo.RecibirDanio(AtaqueBase * 2); // Causa el doble de su ataque base (56)
    }
}
```
**¿Qué hace `sealed`?** Marca a `JefeFinal` como el punto final de esa rama de herencia (además permite pequeñas optimizaciones del compilador al saber que no habrá subclases).

---

## 5. Cuidado: cuándo NO usar herencia

La herencia crea un [acoplamiento fuerte](# "Dependencia rígida entre clases padre e hija: cambiar el padre puede afectar a todas las hijas"). Si te encuentras creando jerarquías gigantes como `Personaje -> Humano -> Guerrero -> GuerreroMagoConArco`, es señal de que necesitas **Interfaces y Composición** (el tema del Nivel 5).

---

## 🧪 Mini-Reto del Nivel 4

Diseña una clase `Arquero : Personaje`:
1. Vida máxima `100`, ataque base `14`.
2. Su `UsarHabilidadEspecial(Personaje objetivo)` dispara una *Flecha Precisa* que tiene un 50% de probabilidad de hacer golpe crítico (`AtaqueBase * 2.5`) y si no, hace `AtaqueBase * 1.4`.

---

## 📌 Resumen

- La **herencia** comparte estado y comportamiento común entre clases relacionadas (`Es un`).
- `abstract` obliga a las subclases a implementar comportamientos obligatorios; `virtual` + `override` permite personalizarlos.
- El **polimorfismo** permite escribir código genérico que funciona con cualquier subclase presente o futura.

---

⬅️ [Nivel 3 — Encapsulamiento](03-encapsulamiento.md) | ➡️ **Siguiente:** [Nivel 5 — Interfaces y Composición](05-interfaces-y-composicion.md)
