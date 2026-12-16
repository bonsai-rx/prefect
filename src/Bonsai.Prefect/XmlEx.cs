using System.Linq;
using System.Xml.Linq;

namespace Bonsai.Prefect;

internal static class XmlEx
{
    public static XDocument LoadLowercase(string path)
    {
        XDocument document = XDocument.Load(path);
        foreach (XElement element in document.Descendants())
        {
            element.Name = element.Name.Namespace + element.Name.LocalName.ToLowerInvariant();
            element.ReplaceAttributes(element.Attributes()
                .Select(attribute => new XAttribute(
                    attribute.Name.Namespace + attribute.Name.LocalName.ToLowerInvariant(),
                    attribute.Value.ToLowerInvariant()))
                .ToList());
        }

        foreach (XText text in document.DescendantNodes().OfType<XText>())
            text.Value = text.Value.ToLowerInvariant();

        return document;
    }
}
