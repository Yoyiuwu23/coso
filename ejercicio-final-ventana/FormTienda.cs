using RpgConsola.Items;
using RpgConsola.Models;

namespace RpgVentana;

/// <summary>
/// Ventana de tienda del mercader: compra de ítems, forja de armadura y venta de objetos (60%).
/// </summary>
public class FormTienda : Form
{
    private readonly Personaje _heroe;
    private readonly Label _lblOro;
    private readonly Label _lblArmaduraEquipada;
    private readonly ListBox _lstVenta;

    public bool HuboCambios { get; private set; }

    public FormTienda(Personaje heroe)
    {
        _heroe = heroe;

        Text = "🏪 Tienda del Mercader y Forja";
        ClientSize = new Size(700, 410);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(20, 22, 30);
        ForeColor = Color.FromArgb(235, 238, 245);
        Font = new Font("Segoe UI", 9.5f);

        _lblOro = new Label
        {
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Color.FromArgb(245, 198, 92),
            Bounds = new Rectangle(16, 12, 668, 26)
        };

        // Panel izquierdo: Comprar y Forjar
        var grpComprar = new GroupBox
        {
            Text = "🛒 Comprar y Forjar",
            ForeColor = Color.FromArgb(145, 195, 255),
            Bounds = new Rectangle(16, 46, 332, 348)
        };

        var productos = new (string Texto, Func<Item> Crear)[]
        {
            ("Poción Menor (+35 HP) — 15 oro", () => new Pocion("Poción Menor", 35, Rareza.Comun, 15)),
            ("Poción Mayor (+70 HP) — 35 oro", () => new Pocion("Poción Mayor", 70, Rareza.Raro, 35)),
            ("Espada Rúnica (+12 ATK) — 55 oro", () => new Arma("Espada Rúnica", 12, Rareza.Epico, 55)),
            ("Cota de Malla (-20% daño) — 40 oro", () => new Armadura("Cota de Malla", 0.20, Rareza.Raro, 40)),
            ("Placa del Guardián (-35% daño) — 80 oro", () => new Armadura("Placa del Guardián", 0.35, Rareza.Epico, 80))
        };

        for (int i = 0; i < productos.Length; i++)
        {
            var producto = productos[i];
            var btn = new Button
            {
                Text = producto.Texto,
                BackColor = Color.FromArgb(40, 48, 66),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(12, 26 + i * 42, 308, 36)
            };
            btn.Click += (_, _) => Comprar(producto.Crear());
            grpComprar.Controls.Add(btn);
        }

        _lblArmaduraEquipada = new Label
        {
            ForeColor = Color.FromArgb(175, 185, 205),
            Font = new Font("Segoe UI", 8.5f),
            Bounds = new Rectangle(12, 246, 308, 22)
        };

        var btnForjar = new Button
        {
            Text = "🔨 Forjar armadura equipada (+5%) — 30 oro",
            BackColor = Color.FromArgb(120, 82, 36),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Bounds = new Rectangle(12, 272, 308, 38)
        };
        btnForjar.Click += (_, _) => ForjarArmadura();

        grpComprar.Controls.Add(_lblArmaduraEquipada);
        grpComprar.Controls.Add(btnForjar);

        // Panel derecho: Vender del inventario
        var grpVender = new GroupBox
        {
            Text = "💰 Vender Objetos (60% del valor)",
            ForeColor = Color.FromArgb(130, 210, 160),
            Bounds = new Rectangle(362, 46, 322, 348)
        };

        _lstVenta = new ListBox
        {
            BackColor = Color.FromArgb(28, 32, 44),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Bounds = new Rectangle(12, 26, 298, 250)
        };

        var btnVender = new Button
        {
            Text = "💰 Vender Seleccionado",
            BackColor = Color.FromArgb(46, 130, 82),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Bounds = new Rectangle(12, 288, 190, 38)
        };
        btnVender.Click += (_, _) => VenderSeleccionado();

        var btnCerrar = new Button
        {
            Text = "Cerrar",
            BackColor = Color.FromArgb(55, 60, 74),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Bounds = new Rectangle(212, 288, 98, 38)
        };
        btnCerrar.Click += (_, _) => Close();

        grpVender.Controls.AddRange(new Control[] { _lstVenta, btnVender, btnCerrar });
        Controls.AddRange(new Control[] { _lblOro, grpComprar, grpVender });

        RefrescarVista();
    }

    private void RefrescarVista()
    {
        _lblOro.Text = $"🪙 Oro disponible: {_heroe.Oro} | Mochila: {_heroe.Inventario.Cantidad}/{_heroe.Inventario.CapacidadMaxima}";
        _lblArmaduraEquipada.Text = _heroe.ArmaduraEquipada is not null
            ? $"Equipada: {_heroe.ArmaduraEquipada}"
            : "Equipada: Sin armadura";

        _lstVenta.Items.Clear();
        foreach (Item item in _heroe.Inventario.Objetos)
        {
            int venta = Math.Max(1, (int)Math.Round(item.Precio * 0.6));
            _lstVenta.Items.Add($"{item} — Venta: {venta} oro");
        }
        if (_lstVenta.Items.Count > 0)
            _lstVenta.SelectedIndex = 0;
    }

    private void Comprar(Item compra)
    {
        if (!_heroe.GastarOro(compra.Precio))
        {
            MessageBox.Show("No tienes oro suficiente.", "Tienda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!_heroe.Inventario.Agregar(compra))
        {
            _heroe.GanarOro(compra.Precio);
            MessageBox.Show("Tu inventario está lleno.", "Tienda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        HuboCambios = true;
        RefrescarVista();
    }

    private void ForjarArmadura()
    {
        const int costoForja = 30;
        if (_heroe.ArmaduraEquipada is null)
        {
            MessageBox.Show("No tienes ninguna armadura equipada.", "Forja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!_heroe.GastarOro(costoForja))
        {
            MessageBox.Show($"Necesitas {costoForja} de oro para forjar.", "Forja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_heroe.ArmaduraEquipada.Mejorar(0.05))
        {
            HuboCambios = true;
            RefrescarVista();
            MessageBox.Show($"¡Forja exitosa! {_heroe.ArmaduraEquipada}", "Forja", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            _heroe.GanarOro(costoForja);
            MessageBox.Show(
                "No se pudo mejorar la armadura (ya está al máximo 75% o falta completar el TODO Reto 6 en Items/Armadura.cs).",
                "Forja",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    private void VenderSeleccionado()
    {
        int idx = _lstVenta.SelectedIndex;
        if (idx < 0 || idx >= _heroe.Inventario.Objetos.Count)
            return;

        Item elegido = _heroe.Inventario.Objetos[idx];
        int ganancia = Math.Max(1, (int)Math.Round(elegido.Precio * 0.6));
        _heroe.Inventario.Quitar(elegido);
        _heroe.GanarOro(ganancia);
        HuboCambios = true;
        RefrescarVista();
    }
}
