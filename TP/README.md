# TP - Optimisation des images

## Donnees de test

- Nombre d'images source : `40` (20 urls, 20 downloaded from unslpash)
- Dossier source : `images-input`
- Dossiers de sortie :
  - `images-output-sequentiel
  - `images-output-parallel`

## Resultats d'execution

### Sortie console obtenue pour le MVP :

```text
/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/TP
--optimisation des images--
images trouvées : 20
[SEQ] image 1/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/ruben-mavarez-1EOYvjbBjwk-unsplash.jpg
[SEQ] image 2/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/aaron-burden-0ELcDlSjOgU-unsplash.jpg
[SEQ] image 3/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-Njk2SvRV9qA-unsplash.jpg
[SEQ] image 4/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-tJ3Ep0B9yws-unsplash.jpg
[SEQ] image 5/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/bruno-guerrero-yRoUxhv-I0I-unsplash.jpg
[SEQ] image 6/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/kseniia-lobko-e1FBsZ55rcQ-unsplash.jpg
[SEQ] image 7/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/jorgen-hendriksen-plM5yFIxgos-unsplash.jpg
[SEQ] image 8/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/zhang-qc-WrmGyICcM6A-unsplash.jpg
[SEQ] image 9/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/weliton-soranzo-j6C5qIt-B8w-unsplash.jpg
[SEQ] image 10/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/tommao-wang-FM9i9GkzKZY-unsplash.jpg
[SEQ] image 11/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/dmytro-koplyk-ueMME9Eao18-unsplash.jpg
[SEQ] image 12/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/wolfgang-hasselmann-lLemmyQyC_w-unsplash.jpg
[SEQ] image 13/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-87Cny2M2miA-unsplash.jpg
[SEQ] image 14/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/nuki-chikhladze-8QQvtBW2Qpw-unsplash.jpg
[SEQ] image 15/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/felix-rottmann-BaFoAsawNcI-unsplash.jpg
[SEQ] image 16/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/lightman-qian-9kKCqCGlj4g-unsplash.jpg
[SEQ] image 17/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/luise-and-nic-qFPLhSHuAKE-unsplash.jpg
[SEQ] image 18/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/atul-pandey-Jx9B0mdGb94-unsplash.jpg
[SEQ] image 19/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-_9DeqIMvCe0-unsplash.jpg
[SEQ] image 20/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-18az_0EBtH8-unsplash.jpg
-----version sequentielle : 24469 ms
[PAR] image 1/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/zhang-qc-WrmGyICcM6A-unsplash.jpg
[PAR] image 2/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-Njk2SvRV9qA-unsplash.jpg
[PAR] image 3/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/tommao-wang-FM9i9GkzKZY-unsplash.jpg
[PAR] image 4/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/bruno-guerrero-yRoUxhv-I0I-unsplash.jpg
[PAR] image 5/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/aaron-burden-0ELcDlSjOgU-unsplash.jpg
[PAR] image 6/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/jorgen-hendriksen-plM5yFIxgos-unsplash.jpg
[PAR] image 7/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/ruben-mavarez-1EOYvjbBjwk-unsplash.jpg
[PAR] image 8/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/nuki-chikhladze-8QQvtBW2Qpw-unsplash.jpg
[PAR] image 9/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/weliton-soranzo-j6C5qIt-B8w-unsplash.jpg
[PAR] image 10/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/dmytro-koplyk-ueMME9Eao18-unsplash.jpg
[PAR] image 11/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/wolfgang-hasselmann-lLemmyQyC_w-unsplash.jpg
[PAR] image 12/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-tJ3Ep0B9yws-unsplash.jpg
[PAR] image 13/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-_9DeqIMvCe0-unsplash.jpg
[PAR] image 14/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-87Cny2M2miA-unsplash.jpg
[PAR] image 15/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/atul-pandey-Jx9B0mdGb94-unsplash.jpg
[PAR] image 16/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-18az_0EBtH8-unsplash.jpg
[PAR] image 17/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/felix-rottmann-BaFoAsawNcI-unsplash.jpg
[PAR] image 18/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/lightman-qian-9kKCqCGlj4g-unsplash.jpg
[PAR] image 19/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/luise-and-nic-qFPLhSHuAKE-unsplash.jpg
[PAR] image 20/20 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/kseniia-lobko-e1FBsZ55rcQ-unsplash.jpg
-----version parallel----- : 4500 ms

comparaison des deux versions
sequentiel: 24469 ms
parallel: 4500 ms
speedup sequentiel vs parallel x5,44

Process finished with exit code 0.

```

### Sortie console pour la V1 :

```text
/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/TP
--optimisation des images--
urls trouvees dans urls.json : 20
downloaded 1/20
downloaded 2/20
downloaded 3/20
downloaded 4/20
downloaded 5/20
downloaded 6/20
downloaded 7/20
downloaded 8/20
downloaded 9/20
downloaded 10/20
downloaded 11/20
downloaded 12/20
downloaded 13/20
downloaded 14/20
downloaded 15/20
downloaded 16/20
downloaded 17/20
downloaded 18/20
downloaded 19/20
downloaded 20/20
images trouvées : 40
[SEQ] image 1/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/ruben-mavarez-1EOYvjbBjwk-unsplash.jpg
[SEQ] image 2/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/aaron-burden-0ELcDlSjOgU-unsplash.jpg
[SEQ] image 3/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-Njk2SvRV9qA-unsplash.jpg
[SEQ] image 4/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-tJ3Ep0B9yws-unsplash.jpg
[SEQ] image 5/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_8.jpg
[SEQ] image 6/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/bruno-guerrero-yRoUxhv-I0I-unsplash.jpg
[SEQ] image 7/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_17.jpg
[SEQ] image 8/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_16.jpg
[SEQ] image 9/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_9.jpg
[SEQ] image 10/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_14.jpg
[SEQ] image 11/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_15.jpg
[SEQ] image 12/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/kseniia-lobko-e1FBsZ55rcQ-unsplash.jpg
[SEQ] image 13/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_11.jpg
[SEQ] image 14/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/jorgen-hendriksen-plM5yFIxgos-unsplash.jpg
[SEQ] image 15/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_10.jpg
[SEQ] image 16/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_12.jpg
[SEQ] image 17/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/zhang-qc-WrmGyICcM6A-unsplash.jpg
[SEQ] image 18/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_13.jpg
[SEQ] image 19/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/weliton-soranzo-j6C5qIt-B8w-unsplash.jpg
[SEQ] image 20/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_1.jpg
[SEQ] image 21/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/tommao-wang-FM9i9GkzKZY-unsplash.jpg
[SEQ] image 22/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_2.jpg
[SEQ] image 23/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_20.jpg
[SEQ] image 24/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_3.jpg
[SEQ] image 25/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_7.jpg
[SEQ] image 26/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/dmytro-koplyk-ueMME9Eao18-unsplash.jpg
[SEQ] image 27/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_18.jpg
[SEQ] image 28/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_19.jpg
[SEQ] image 29/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/wolfgang-hasselmann-lLemmyQyC_w-unsplash.jpg
[SEQ] image 30/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_6.jpg
[SEQ] image 31/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-87Cny2M2miA-unsplash.jpg
[SEQ] image 32/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_4.jpg
[SEQ] image 33/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/nuki-chikhladze-8QQvtBW2Qpw-unsplash.jpg
[SEQ] image 34/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/felix-rottmann-BaFoAsawNcI-unsplash.jpg
[SEQ] image 35/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/lightman-qian-9kKCqCGlj4g-unsplash.jpg
[SEQ] image 36/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_5.jpg
[SEQ] image 37/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/luise-and-nic-qFPLhSHuAKE-unsplash.jpg
[SEQ] image 38/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/atul-pandey-Jx9B0mdGb94-unsplash.jpg
[SEQ] image 39/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-_9DeqIMvCe0-unsplash.jpg
[SEQ] image 40/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-18az_0EBtH8-unsplash.jpg
-----version sequentielle : 29400 ms
[PAR] image 1/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_7.jpg
[PAR] image 2/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_14.jpg
[PAR] image 3/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_2.jpg
[PAR] image 4/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_17.jpg
[PAR] image 5/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_12.jpg
[PAR] image 6/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_19.jpg
[PAR] image 7/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_20.jpg
[PAR] image 8/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_15.jpg
[PAR] image 9/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_3.jpg
[PAR] image 10/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_16.jpg
[PAR] image 11/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_11.jpg
[PAR] image 12/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_9.jpg
[PAR] image 13/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_1.jpg
[PAR] image 14/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/zhang-qc-WrmGyICcM6A-unsplash.jpg
[PAR] image 15/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_13.jpg
[PAR] image 16/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/ruben-mavarez-1EOYvjbBjwk-unsplash.jpg
[PAR] image 17/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/weliton-soranzo-j6C5qIt-B8w-unsplash.jpg
[PAR] image 18/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/jorgen-hendriksen-plM5yFIxgos-unsplash.jpg
[PAR] image 19/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/dmytro-koplyk-ueMME9Eao18-unsplash.jpg
[PAR] image 20/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/wolfgang-hasselmann-lLemmyQyC_w-unsplash.jpg
[PAR] image 21/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_10.jpg
[PAR] image 22/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_18.jpg
[PAR] image 23/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-tJ3Ep0B9yws-unsplash.jpg
[PAR] image 24/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_6.jpg
[PAR] image 25/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/tommao-wang-FM9i9GkzKZY-unsplash.jpg
[PAR] image 26/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_8.jpg
[PAR] image 27/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-87Cny2M2miA-unsplash.jpg
[PAR] image 28/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_4.jpg
[PAR] image 29/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/aaron-burden-0ELcDlSjOgU-unsplash.jpg
[PAR] image 30/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-_9DeqIMvCe0-unsplash.jpg
[PAR] image 31/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/nuki-chikhladze-8QQvtBW2Qpw-unsplash.jpg
[PAR] image 32/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/spenser-sembrat-18az_0EBtH8-unsplash.jpg
[PAR] image 33/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/felix-rottmann-BaFoAsawNcI-unsplash.jpg
[PAR] image 34/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/bruno-guerrero-yRoUxhv-I0I-unsplash.jpg
[PAR] image 35/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/doncoombez-Njk2SvRV9qA-unsplash.jpg
[PAR] image 36/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/luise-and-nic-qFPLhSHuAKE-unsplash.jpg
[PAR] image 37/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/kseniia-lobko-e1FBsZ55rcQ-unsplash.jpg
[PAR] image 38/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/lightman-qian-9kKCqCGlj4g-unsplash.jpg
[PAR] image 39/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/download_5.jpg
[PAR] image 40/40 :/Users/pierre/RiderProjects/M1dev2026/TP/bin/Debug/net10.0/images-input/atul-pandey-Jx9B0mdGb94-unsplash.jpg
-----version parallel----- : 5687 ms

comparaison des deux versions
sequentiel: 29400 ms
parallel: 5687 ms
speedup sequentiel vs parallel x5,17

Process finished with exit code 0.


```

## Analyse

La version parallel est donc environ 5 fois plus rapide que la version sequentielle sur ce jeu de données.
