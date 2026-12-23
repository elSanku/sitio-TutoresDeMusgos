//INI SPEC-008
namespace Tutores.Domain.Seo;

public sealed record FaqItem(string Question, string Answer);

public static class FaqCatalog
{
    public static IReadOnlyList<FaqItem> DefaultItems { get; } =
    [
        new(
            "¿Cada cuánto tiempo debo hidratar el musgo Sphagnum del tutor?",
            "En interior en Santiago suele bastar 1 a 2 veces por semana según calefacción o ventilación. Si el musgo se siente seco al tacto, riega despacio desde arriba para que absorba el agua sin escurrir."
        ),
        new(
            "¿Cómo se apila otro tutor cuando la planta supera la altura?",
            "El módulo superior cuenta con un acople directo sin herramientas. Solo encajas la base del nuevo tutor sobre el borde superior del instalado, sin desenterrar ni dañar las raíces en el sustrato."
        ),
        new(
            "¿La malla plástica se oxida o se pudre con el riego constante?",
            "No. A diferencia de los tutores con varilla metálica o palo de madera, la estructura es 100% malla plástica rígida libre de metal y madera, diseñada para mantener humedad continua."
        ),
        new(
            "¿Sirven para interior y terraza techada?",
            "Sí. Funcionan excelente en interior luminoso y terrazas techadas. En exterior con sol directo de verano la evaporación es mayor, por lo que conviene revisar la humedad del musgo con más frecuencia."
        ),
        new(
            "¿Qué comunas cubren y cuánto tarda el despacho en Santiago?",
            "Despachamos en todas las comunas urbanas del Gran Santiago (y coordinamos comunas cercanas como Colina o Puente Alto). Las entregas se coordinan por WhatsApp con plazo referencial de 24 a 72 horas hábiles."
        ),
        new(
            "¿Hacen pedidos especiales o ventas mayoristas para viveros?",
            "Sí. Si necesitas medidas distintas o volumen para vivero o tienda de plantas, escríbenos desde la sección de Contacto o directo por WhatsApp para cotizar."
        )
    ];
}
//FIN SPEC-008