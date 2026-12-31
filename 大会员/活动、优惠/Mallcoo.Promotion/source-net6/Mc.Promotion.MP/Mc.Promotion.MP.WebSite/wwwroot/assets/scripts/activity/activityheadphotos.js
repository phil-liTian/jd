(function (root, factory) {
    if (typeof module === 'object' && module.exports) module.exports = factory();
    else root.ActivityHeadPhotoList = factory();
}(typeof window !== 'undefined' ? window : this, function () {
    'use strict';
    function ActivityHeadPhotoList(photos, photo) {
        this.photos = photos && photos.length ? photos.slice() : (photo ? [photo] : []);
    }
    ActivityHeadPhotoList.prototype.getPhotos = function () { return this.photos.slice(); };
    ActivityHeadPhotoList.prototype.getPhoto = function () { return this.photos[0] || ''; };
    ActivityHeadPhotoList.prototype.add = function (photo) {
        if (!photo || this.photos.length >= 10) return false;
        this.photos.push(photo);
        return true;
    };
    ActivityHeadPhotoList.prototype.remove = function (index) {
        if (index >= 0 && index < this.photos.length) this.photos.splice(index, 1);
    };
    ActivityHeadPhotoList.prototype.move = function (from, to) {
        if (from < 0 || to < 0 || from >= this.photos.length || to >= this.photos.length || from === to) return;
        this.photos.splice(to, 0, this.photos.splice(from, 1)[0]);
    };
    return ActivityHeadPhotoList;
}));
