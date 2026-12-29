using System;
using System.Collections.Generic;
using System.Linq;
using MapPoolSelector;

int passed = 0;
void Check(bool valid, string name)
{
    if (!valid) throw new Exception(name);
    Console.WriteLine("OK " + name);
    passed++;
}
var p = new Pool("");
var all = new HashSet<string>{"A","B","C,=È世界"};
Check(all.All(p.Includes), "default all");
Check(!p.Apply(all,all,new HashSet<string>()) && all.All(p.Includes), "empty apply rejected");
Check(p.Apply(all,all,new HashSet<string>{"B"}) && all.Single(p.Includes)=="B", "one selected");
var loaded = new Pool(p.Encode());
Check(all.Single(loaded.Includes)=="B", "persistence and Unicode IDs");
Check(loaded.Includes("D"), "new map");
Check(!loaded.RestoreIfEmpty(Array.Empty<string>()) && !loaded.Includes("A"), "transient empty");
Check(loaded.RestoreIfEmpty(new[]{"A","C,=È世界"}) && all.All(loaded.Includes), "removed last selection");
Check(!p.Apply(new[]{"A"},all,new HashSet<string>{"B"}), "stale selection rejected");
Check(p.Apply(new[]{"A","B","D"},all,new HashSet<string>{"A"}) && p.Includes("D"), "arrival during edit");
Check(p.Apply(all,all,all) && p.Encode()=="", "select all");
Check(new Pool("%%%").Includes("A"), "invalid settings");
Check(MenuRules.Italian("it") && MenuRules.Italian("IT-it") && MenuRules.Italian("it_IT"), "Italian locales");
Check(!MenuRules.Italian(null) && !MenuRules.Italian("en-US") && !MenuRules.Italian("fr"), "English fallback");
Check(MenuRules.Title("Titolo","Title","ID")=="Titolo", "localized name");
Check(MenuRules.Title(null,"Custom","ID")=="Custom" && MenuRules.Title(" ",null,"ID")=="ID", "custom map fallbacks");
var place = MenuRules.Position(122,257,310,45,65,58,20,false);
Check(place.x==189.5f && place.y==55, "between Customize and Invite");
Check(MenuRules.Position(122,257,310,45,65,58,20,false,174)==(174f,55f), "Maps centered over Settings");
Check(MenuRules.Position(122,257,310,45,65,58,20,false,130).x==160, "protect Customize badge");
Check(MenuRules.Position(122,257,310,45,65,58,20,false,240).x==219, "protect Invite");
var narrow = MenuRules.Position(220,257,310,45,65,58,20,false);
Check(narrow.y-10>=74 && narrow.x+29==310, "narrow row");
Check(MenuRules.Position(122,257,310,45,65,58,20,true).y==narrow.y, "occupied by another mod");
for (int gap=0;gap<200;gap++)
for (int width=35;width<135;width++)
{
    var p1=MenuRules.Position(200-gap,200,270,45,65,width,20,false,145);
    if (p1.y-10<74 && (p1.x-width/2f<200-gap+9 || p1.x+width/2f>191))
        throw new Exception("button overlap");
}
Check(true,"20,000 combinations of gap and label width");
Console.WriteLine($"{passed} checks passed");

