# Once CoddingCat fixes the issues with the sliding particles, I will immediately deprecate this mod.

**I made this mod only because CoddingCat has been quite inactive recently. Many issues have been reported since the latest release, but none have been even acknowledged (My guess is that he is very busy with IRL stuff or other mods).**

---

If you have played with the SlidingCompany mod by CoddingCat, you know very well that sliding on surfaces SPAMS a bajillion error logs about an EmitDust() function. This is because in SlidingCompany's code, _something_ in that function is NOT supposed to be _null_, but it actually is, which is what causes this chaos.

After some time, I had an idea of making this mod, which stops EmitDust() from running, which means nothing that is broken will execute, solving the errors. In the end, it's just benefit, because the normal mod particles (sadly) still aren't working.
