# 🔐 Soluciones de Referencia — Las Crónicas de C#

> **Recomendación:** Intenta resolver primero cada [`TODO`](# "Marcador en el código que indica dónde debes escribir tu solución") siguiendo [INSTRUCCIONES.md](INSTRUCCIONES.md "Guía paso a paso de los 6 retos del ejercicio final"). Usa cada bloque desplegable solo para verificar tu solución o desbloquearte.

---

## Reto 1 — `Models/Personaje.cs` (`SubirDeNivel`)

<details>
<summary>Ver solución del Reto 1</summary>

```csharp
protected virtual void SubirDeNivel()
{
    Nivel++;
    VidaMaxima += 20;
    AtaqueBase += 4;
    Vida = VidaMaxima;
}
```

</details>

---

## Reto 2A — `Models/Mago.cs` (`UsarHabilidadEspecial`)

<details>
<summary>Ver solución del Reto 2A</summary>

```csharp
public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
{
    const int costoMana = 20;

    if (Mana < costoMana)
    {
        int danioBasico = Atacar(objetivo);
        return ($"💨 {Nombre} no tiene maná suficiente y lanza un ataque básico.", danioBasico);
    }

    Mana -= costoMana;
    int danioMagico = AtaqueTotal * 2 + 12;
    int danioReal = objetivo.RecibirDanio(danioMagico);
    return ($"🔥 {Nombre} conjura ¡BOLA DE FUEGO! (Maná: {Mana}/{ManaMaximo})", danioReal);
}
```

</details>

---

## Reto 2B — `Models/Arquero.cs` (`UsarHabilidadEspecial`)

<details>
<summary>Ver solución del Reto 2B</summary>

```csharp
public override (string Mensaje, int Danio) UsarHabilidadEspecial(ICombate objetivo)
{
    bool esCritico = _rng.NextDouble() < ProbabilidadCritico;

    if (esCritico)
    {
        int danioCalculado = (int)Math.Round(AtaqueTotal * 2.5);
        int danioReal = objetivo.RecibirDanio(danioCalculado);
        return ($"🎯 ¡GOLPE CRÍTICO! {Nombre} atraviesa a {objetivo.Nombre} con Flecha Precisa.", danioReal);
    }
    else
    {
        int danioCalculado = (int)Math.Round(AtaqueTotal * 1.3);
        int danioReal = objetivo.RecibirDanio(danioCalculado);
        return ($"🏹 {Nombre} dispara Flecha Precisa contra {objetivo.Nombre}.", danioReal);
    }
}
```

</details>

---

## Reto 3 — `Items/Pocion.cs` (`Usar`)

<details>
<summary>Ver solución del Reto 3</summary>

```csharp
public string Usar(Personaje usuario)
{
    int curado = usuario.Curar(PuntosCuracion);
    return $"🧪 {usuario.Nombre} bebe {Nombre} y recupera {curado} HP (HP: {usuario.Vida}/{usuario.VidaMaxima}).";
}
```

</details>

---

## Reto 4 — `Models/Inventario.cs` (`ObtenerPorTipo` y `ValorTotal`)

<details>
<summary>Ver solución del Reto 4</summary>

```csharp
public IEnumerable<TSubtipo> ObtenerPorTipo<TSubtipo>()
{
    return _objetos.OfType<TSubtipo>();
}

public int ValorTotal()
{
    return _objetos.Sum(item => item.Precio);
}
```

</details>

---

## Reto 5 — `Engine/MotorCombate.cs` (Disparar evento `EnemigoDerrotado`)

<details>
<summary>Ver solución del Reto 5</summary>

Dentro del bloque `if (!enemigo.EstaVivo)` en `EjecutarCombate`:

```csharp
EnemigoDerrotado?.Invoke(heroe, enemigo);
```

</details>

---

## Reto 6 — `Items/Armadura.cs` (`Mejorar`)

<details>
<summary>Ver solución del Reto 6</summary>

```csharp
public bool Mejorar(double incrementoPorcentaje)
{
    if (incrementoPorcentaje <= 0 || ReduccionPorcentaje >= ReduccionMaxima)
        return false;

    double anterior = ReduccionPorcentaje;
    ReduccionPorcentaje += incrementoPorcentaje;
    return ReduccionPorcentaje > anterior;
}
```

</details>

---

⬅️ [Volver a INSTRUCCIONES.md](INSTRUCCIONES.md) | 🏠 [Volver al índice](../README.md)
