using AAModClassic._Content._Misc.__Hardmode.Items.Consumables;
using AAModClassic._Content.Terrarium.___PreHardmode.Items.Materials;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Tiles
{
    public class SanctuaryHeart : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SanctuaryHeart_Tile>());
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<TerraShard>(), 10);
            recipe.AddIngredient(ItemID.DirtBlock, 25);
            recipe.AddIngredient(ItemID.StoneBlock, 75);
            recipe.Register();
        }
    }
}
