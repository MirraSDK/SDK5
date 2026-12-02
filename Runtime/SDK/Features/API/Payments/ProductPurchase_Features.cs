using MirraGames.SDK.SourceGenerator;
using MirraGames.SDK.Common;
using UnityEngine;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class ProductPurchase_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<ProductPurchase_Features> { }
#endif

        public ProductPurchase_Features() {
            SetInfo("Product Purchase", nameof(IPayments), nameof(PaymentsProvider));

            CreateButton(nameof(IProductPurchase.GetProductData), () => {
                Debug.Log(MirraSDK.Payments.GetProductData("customProduct"));
            });
            CreateButton(nameof(IProductPurchase.IsAlreadyPurchased), () => {
                Debug.Log(MirraSDK.Payments.IsAlreadyPurchased("customProduct"));
            });
            CreateButton($"{nameof(IProductPurchase.Purchase)} (callback)", () => {
                MirraSDK.Payments.Purchase("customProduct", () => {
                    Debug.Log("Product purchase success: 'customProduct'");
                }, () => {
                    Debug.LogError("Product purchase error: 'customProduct'");
                });
            });
        }

    }

}